namespace Zentin.Payment.Domain.Abstractions;

public interface IAuditable
{
    DateTime CreatedOnUtc { get; }
    DateTime UpdatedOnUtc { get; }
}

public abstract class BaseEntity : IAuditable
{
    // Audit timestamps may only be written by infrastructure interceptors via EF properties; domain code must not tamper with them
    public DateTime CreatedOnUtc { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedOnUtc { get; private set; } = DateTime.UtcNow;
}