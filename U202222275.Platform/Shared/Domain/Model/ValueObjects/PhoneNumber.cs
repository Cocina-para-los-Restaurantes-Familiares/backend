using System.Text.RegularExpressions;

namespace U202222275.Platform.Shared.Domain.Model.ValueObjects;

/// <summary>
/// Represents a validated phone number value object.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public sealed record PhoneNumber
{
    private static readonly Regex PhoneRegex = new(@"^\+?[1-9]\d{1,14}$", RegexOptions.Compiled);

    public string Value { get; }

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Phone number cannot be null or empty.", nameof(value));
        if (!PhoneRegex.IsMatch(value))
            throw new ArgumentException("Invalid phone number format. Use E.164 format (e.g., +1234567890).", nameof(value));
        Value = value;
    }

    public override string ToString() => Value;
}