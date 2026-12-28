namespace Torq.Domain.Entities;

/// <summary>Server-side shopping cart owned by a single authenticated user.</summary>
public sealed class Cart
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public ICollection<CartItem> Items { get; private set; } = new List<CartItem>();

    private Cart() { }

    public static Cart Create(Guid userId) => new()
    {
        Id = Guid.CreateVersion7(),
        UserId = userId,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    public void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}
