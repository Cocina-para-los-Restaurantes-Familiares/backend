using Swashbuckle.AspNetCore.Annotations;

namespace U202222275.Platform.Dealership.Interfaces.REST.Resources;

/// <summary>
/// Dealer resource for API responses.
/// </summary>
/// <param name="Id">Database ID of the dealer.</param>
/// <param name="DealerId">Business identifier of the dealer.</param>
/// <param name="ContactName">Full name of the contact.</param>
/// <param name="ContactEmail">Email address of the dealer.</param>
/// <param name="ContactPhone">Phone number of the dealer.</param>
/// <param name="CompanyName">Company name of the dealer.</param>
/// <param name="City">City of the dealer.</param>
/// <param name="ProvinceOrState">Province or state of the dealer.</param>
/// <param name="CountryOrRegion">Country or region of the dealer.</param>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
[SwaggerSchema(Description = "A dealer resource")]
public record DealerResource(
    [SwaggerParameter(Description = "Database ID")] int Id,
    [SwaggerParameter(Description = "Business identifier (GUID)")] string DealerId,
    [SwaggerParameter(Description = "Contact full name")] string ContactName,
    [SwaggerParameter(Description = "Contact email")] string ContactEmail,
    [SwaggerParameter(Description = "Contact phone")] string ContactPhone,
    [SwaggerParameter(Description = "Company name")] string CompanyName,
    [SwaggerParameter(Description = "City")] string City,
    [SwaggerParameter(Description = "Province or state")] string? ProvinceOrState,
    [SwaggerParameter(Description = "Country or region")] string CountryOrRegion
);