using Microsoft.EntityFrameworkCore;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Cart.Dtos;
using Torq.Domain.Entities;
using Torq.Domain.Exceptions;
using Torq.Domain.Services;
using Torq.Infrastructure.Persistence;

namespace Torq.Infrastructure.Commerce;

/// <summary>EF Core implementation of <see cref="ICartService"/> using server-side pricing calculations.</summary>
public sealed class CartService(TorqDbContext db) : ICartService
{
    public async Task<CartDto> GetCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var cart = await LoadCartAsync(userId, cancellationToken);
        return cart is null ? EmptyCart() : MapToDto(cart);
    }

    public async Task<CartDto> AddItemAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == productId && p.IsActive, cancellationToken)
            ?? throw ResourceNotFoundException.ProductById(productId);

        var cart = await LoadCartAsync(userId, cancellationToken);
        if (cart is null)
        {
            cart = Cart.Create(userId);
            await db.Carts.AddAsync(cart, cancellationToken);
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        var targetQuantity = (existingItem?.Quantity ?? 0) + quantity;
        if (product.StockQuantity < targetQuantity)
        {
            throw new InsufficientStockException(
                $"Requested quantity ({targetQuantity}) exceeds available stock ({product.StockQuantity}) for SKU '{product.Sku}'.");
        }

        if (existingItem is null)
        {
            var newItem = CartItem.Create(cart.Id, productId, quantity);
            await db.CartItems.AddAsync(newItem, cancellationToken);
        }
        else
        {
            existingItem.SetQuantity(targetQuantity);
        }

        cart.Touch();
        await db.SaveChangesAsync(cancellationToken);

        // Reload navigation properties for accurate DTO projection.
        var reloaded = await LoadCartAsync(userId, cancellationToken);
        return reloaded is null ? EmptyCart() : MapToDto(reloaded);
    }

    public async Task<CartDto> UpdateItemQuantityAsync(Guid userId, Guid itemId, int quantity, CancellationToken cancellationToken = default)
    {
        var cart = await LoadCartAsync(userId, cancellationToken);
        var item = cart?.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw ResourceNotFoundException.CartItemById(itemId);

        if (!item.Product.IsActive || item.Product.StockQuantity < quantity)
        {
            throw new InsufficientStockException(
                $"Requested quantity ({quantity}) exceeds available stock ({item.Product.StockQuantity}) for SKU '{item.Product.Sku}'.");
        }

        item.SetQuantity(quantity);
        cart!.Touch();
        await db.SaveChangesAsync(cancellationToken);
        return MapToDto(cart);
    }

    public async Task RemoveItemAsync(Guid userId, Guid itemId, CancellationToken cancellationToken = default)
    {
        var cart = await LoadCartAsync(userId, cancellationToken);
        var item = cart?.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw ResourceNotFoundException.CartItemById(itemId);

        db.CartItems.Remove(item);
        cart!.Touch();
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ClearCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var cart = await LoadCartAsync(userId, cancellationToken);
        if (cart is null || cart.Items.Count == 0)
        {
            return;
        }

        db.CartItems.RemoveRange(cart.Items);
        cart.Touch();
        await db.SaveChangesAsync(cancellationToken);
    }

    private Task<Cart?> LoadCartAsync(Guid userId, CancellationToken cancellationToken) =>
        db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

    private static CartDto EmptyCart() =>
        new([], 0m, 0m, 0m, 0m, OrderPricingCalculator.DefaultCurrency);

    private static CartDto MapToDto(Cart cart)
    {
        var items = cart.Items
            .OrderBy(i => i.AddedAt)
            .Select(i => new CartItemDto(
                i.Id,
                i.ProductId,
                i.Product.Sku,
                i.Product.Slug,
                i.Product.Name,
                i.Product.Price,
                i.Quantity,
                i.Product.StockQuantity,
                OrderPricingCalculator.RoundMoney(i.Product.Price * i.Quantity),
                i.Product.ImageUrl,
                i.Product.ImageAlt))
            .ToList();

        var pricing = OrderPricingCalculator.Calculate(items.Select(i => (i.UnitPrice, i.Quantity)));
        return new CartDto(
            items,
            pricing.Subtotal,
            pricing.TaxAmount,
            pricing.ShippingAmount,
            pricing.TotalAmount,
            OrderPricingCalculator.DefaultCurrency);
    }
}
