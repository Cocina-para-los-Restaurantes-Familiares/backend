using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace U202222275.Platform.Dealership.Interfaces.REST.Resources;

/// <summary>
/// Request payload for creating a new dealer.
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
[SwaggerSchema(Description = "Request payload to create a new dealer")]
public record CreateDealerResource(
    [Required]
    [SwaggerParameter(Description = "Contact first name (max 100 chars)")] string ContactFirstName,
    
    [Required]
    [SwaggerParameter(Description = "Contact last name (max 100 chars)")] string ContactLastName,
    
    [Required]
    [Phone]
    [SwaggerParameter(Description = "Contact phone number (E.164 format)")] string ContactPhone,
    
    [Required]
    [EmailAddress]
    [SwaggerParameter(Description = "Contact email address")] string ContactEmail,
    
    [Required]
    [StringLength(200)]
    [SwaggerParameter(Description = "Company name (max 200 chars)")] string CompanyName,
    
    [Required]
    [StringLength(100)]
    [SwaggerParameter(Description = "City (max 100 chars)")] string City,
    
    [StringLength(100)]
    [SwaggerParameter(Description = "Province or state (max 100 chars, optional)")] string? ProvinceOrState,
    
    [Required]
    [StringLength(100)]
    [SwaggerParameter(Description = "Country or region (max 100 chars)")] string CountryOrRegion
);