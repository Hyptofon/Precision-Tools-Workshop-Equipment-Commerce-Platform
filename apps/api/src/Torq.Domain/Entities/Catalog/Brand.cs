using Torq.Domain.Exceptions;

namespace Torq.Domain.Entities;

/// <summary>Product brand reference entity used for catalog filtering and SEO metadata.</summary>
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
