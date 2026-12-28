using Torq.Domain.Exceptions;

namespace Torq.Domain.Entities;

/// <summary>Product category reference entity used for catalog filtering and navigation.</summary>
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
