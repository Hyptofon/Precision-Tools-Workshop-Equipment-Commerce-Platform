using Torq.Domain.Exceptions;
using Torq.Domain.Services;

namespace Torq.Domain.Entities;

/// <summary>Catalog product aggregate enforcing positive pricing and non-negative stock invariants.</summary>
public sealed class Product
{
    public Guid Id { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string ShortDescription { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public Guid CategoryId { get; private set; }
    public Guid BrandId { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public string ImageAlt { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public Category Category { get; private set; } = null!;
    public Brand Brand { get; private set; } = null!;

    private Product() { }

    /// <summary>Creates a new active product with normalized SKU/slug and rounded price.</summary>
    /// <param name="sku">Unique stock keeping unit code (normalized to uppercase).</param>
    /// <param name="slug">Unique URL slug (normalized to lowercase).</param>
    /// <param name="name">Display name.</param>
    /// <param name="shortDescription">Brief catalog card summary.</param>
    /// <param name="description">Full product description.</param>
    /// <param name="price">Unit price; must be positive and rounded via <see cref="OrderPricingCalculator.RoundMoney"/>.</param>
    /// <param name="stockQuantity">Initial stock count; must be non-negative.</param>
    /// <param name="categoryId">Owning category identifier.</param>
    /// <param name="brandId">Owning brand identifier.</param>
    /// <param name="imageUrl">Product image URL.</param>
    /// <param name="imageAlt">Accessible image alternative text.</param>
    /// <param name="id">Optional deterministic identifier (used for seeding).</param>
    /// <returns>A newly initialized active <see cref="Product"/> with <see cref="Version"/> = 1.</returns>
    /// <exception cref="DomainRuleException">Required fields are blank, price is non-positive, or stock is negative.</exception>
    public static Product Create(
        string sku,
        string slug,
        string name,
        string shortDescription,
        string description,
        decimal price,
        int stockQuantity,
        Guid categoryId,
        Guid brandId,
        string imageUrl,
        string imageAlt,
        Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new DomainRuleException("Product SKU is required.");
        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainRuleException("Product slug is required.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("Product name is required.");
        if (price <= 0)
            throw new DomainRuleException("Product price must be greater than zero.");
        if (stockQuantity < 0)
            throw new DomainRuleException("Product stock quantity cannot be negative.");

        var now = DateTimeOffset.UtcNow;
        return new Product
        {
            Id = id ?? Guid.CreateVersion7(),
            Sku = sku.Trim().ToUpperInvariant(),
            Slug = slug.Trim().ToLowerInvariant(),
            Name = name.Trim(),
            ShortDescription = shortDescription.Trim(),
            Description = description.Trim(),
            Price = OrderPricingCalculator.RoundMoney(price),
            StockQuantity = stockQuantity,
            CategoryId = categoryId,
            BrandId = brandId,
            ImageUrl = imageUrl.Trim(),
            ImageAlt = imageAlt.Trim(),
            IsActive = true,
            Version = 1,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    /// <summary>Updates editable catalog attributes and increments <see cref="Version"/>.</summary>
    /// <exception cref="DomainRuleException">Name is blank, price is non-positive, or stock is negative.</exception>
    public void UpdateDetails(
        string name,
        string shortDescription,
        string description,
        decimal price,
        int stockQuantity,
        Guid categoryId,
        Guid brandId,
        string imageUrl,
        string imageAlt,
        bool isActive)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("Product name is required.");
        if (price <= 0)
            throw new DomainRuleException("Product price must be greater than zero.");
        if (stockQuantity < 0)
            throw new DomainRuleException("Product stock quantity cannot be negative.");

        Name = name.Trim();
        ShortDescription = shortDescription.Trim();
        Description = description.Trim();
        Price = OrderPricingCalculator.RoundMoney(price);
        StockQuantity = stockQuantity;
        CategoryId = categoryId;
        BrandId = brandId;
        ImageUrl = imageUrl.Trim();
        ImageAlt = imageAlt.Trim();
        IsActive = isActive;
        Version++;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Deducts stock and increments the optimistic concurrency version.</summary>
    /// <remarks>
    /// In the Testing environment only, checkout handlers may intentionally bypass this guard when
    /// <c>QA_FAULT_ALLOW_NEGATIVE_STOCK=true</c> to verify overselling concurrency tests.
    /// </remarks>
    /// <param name="quantity">Units to deduct; must be positive.</param>
    /// <exception cref="DomainRuleException"><paramref name="quantity"/> is not positive.</exception>
    /// <exception cref="InsufficientStockException"><paramref name="quantity"/> exceeds <see cref="StockQuantity"/>.</exception>
    public void DeductStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainRuleException("Quantity must be greater than zero.");
        if (StockQuantity < quantity)
            throw new InsufficientStockException(
                $"Requested quantity ({quantity}) exceeds available stock ({StockQuantity}) for SKU '{Sku}'.");

        StockQuantity -= quantity;
        Version++;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Restores stock (for example, on order cancellation) and increments <see cref="Version"/>.</summary>
    /// <param name="quantity">Units to restore; must be positive.</param>
    /// <exception cref="DomainRuleException"><paramref name="quantity"/> is not positive.</exception>
    public void RestoreStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainRuleException("Quantity must be greater than zero.");

        StockQuantity += quantity;
        Version++;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Soft-deactivates the product so it no longer appears in the public catalog.</summary>
    public void Deactivate()
    {
        IsActive = false;
        Version++;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
