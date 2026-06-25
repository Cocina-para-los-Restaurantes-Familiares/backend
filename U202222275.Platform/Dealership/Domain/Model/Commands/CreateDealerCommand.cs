namespace U202222275.Platform.Dealership.Domain.Model.Commands;

/// <summary>
/// Command for creating a new dealer.
/// </summary>
/// <param name="ContactFirstName">First name of the contact.</param>
/// <param name="ContactLastName">Last name of the contact.</param>
/// <param name="ContactPhone">Phone number of the dealer.</param>
/// <param name="ContactEmail">Email address of the dealer.</param>
/// <param name="CompanyName">Company name of the dealer.</param>
/// <param name="City">City of the dealer.</param>
/// <param name="ProvinceOrState">Province or state of the dealer.</param>
/// <param name="CountryOrRegion">Country or region of the dealer.</param>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public record CreateDealerCommand(
    string ContactFirstName,
    string ContactLastName,
    string ContactPhone,
    string ContactEmail,
    string CompanyName,
    string City,
    string? ProvinceOrState,
    string CountryOrRegion
);