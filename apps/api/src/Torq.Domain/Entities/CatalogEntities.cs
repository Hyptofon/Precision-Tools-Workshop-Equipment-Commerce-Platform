using Torq.Domain.Exceptions;

namespace Torq.Domain.Entities;

public sealed class Category
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private Category() { }

    public static Category Create(string name, string slug, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("Category name is required.");
        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainRuleException("Category slug is required.");

        return new Category
        {
            Id = id ?? Guid.CreateVersion7(),
            Name = name.Trim(),
            Slug = slug.Trim().ToLowerInvariant(),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}

public sealed class Brand
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private Brand() { }

    public static Brand Create(string name, string slug, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("Brand name is required.");
        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainRuleException("Brand slug is required.");

        return new Brand
        {
            Id = id ?? Guid.CreateVersion7(),
            Name = name.Trim(),
            Slug = slug.Trim().ToLowerInvariant(),
            CreatedAt = DateTimeOffset.UtcNow
        };
    }
}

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
            Price = decimal.Round(price, 2, MidpointRounding.AwayFromZero),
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
        Price = decimal.Round(price, 2, MidpointRounding.AwayFromZero);
        StockQuantity = stockQuantity;
        CategoryId = categoryId;
        BrandId = brandId;
        ImageUrl = imageUrl.Trim();
        ImageAlt = imageAlt.Trim();
        IsActive = isActive;
        Version++;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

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

    public void RestoreStock(int quantity)
    {
        if (quantity <= 0)
            throw new DomainRuleException("Quantity must be greater than zero.");

        StockQuantity += quantity;
        Version++;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        Version++;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
