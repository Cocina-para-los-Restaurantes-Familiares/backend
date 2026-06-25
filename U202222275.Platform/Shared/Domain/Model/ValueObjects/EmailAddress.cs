using System.Text.RegularExpressions;

namespace U202222275.Platform.Shared.Domain.Model.ValueObjects;

/// <summary>
/// Represents a validated email address value object.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public sealed record EmailAddress
{
    private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public string Value { get; }

    public EmailAddress(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Email address cannot be null or empty.", nameof(value));
        if (!EmailRegex.IsMatch(value))
            throw new ArgumentException("Invalid email address format.", nameof(value));
        Value = value;
    }

    public override string ToString() => Value;
}