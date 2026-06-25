namespace U202222275.Platform.Dealership.Domain.Model.ValueObjects;

/// <summary>
/// Represents the full name of a dealer contact.
/// </summary>
/// <param name="FirstName">The first name of the contact.</param>
/// <param name="LastName">The last name of the contact.</param>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public sealed record DealerContactName
{
    public string FirstName { get; }
    public string LastName { get; }

    public DealerContactName(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name cannot be null or empty.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name cannot be null or empty.", nameof(lastName));
        FirstName = firstName;
        LastName = lastName;
    }

    public override string ToString() => $"{FirstName} {LastName}";
}