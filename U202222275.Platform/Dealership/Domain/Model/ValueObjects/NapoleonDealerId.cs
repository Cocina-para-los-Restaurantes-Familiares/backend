namespace U202222275.Platform.Dealership.Domain.Model.ValueObjects;

/// <summary>
/// Represents a unique dealer identifier in the Napoleon system.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public sealed record NapoleonDealerId
{
    public Guid Value { get; }

    public NapoleonDealerId(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("NapoleonDealerId cannot be empty.", nameof(value));
        Value = value;
    }

    public static NapoleonDealerId Create() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}