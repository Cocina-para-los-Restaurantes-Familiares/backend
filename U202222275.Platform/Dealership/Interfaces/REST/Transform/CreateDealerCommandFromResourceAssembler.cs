using U202222275.Platform.Dealership.Domain.Model.Commands;
using U202222275.Platform.Dealership.Interfaces.REST.Resources;

namespace U202222275.Platform.Dealership.Interfaces.REST.Transform;

/// <summary>
/// Assembler for converting <see cref="CreateDealerResource"/> to <see cref="CreateDealerCommand"/>.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public static class CreateDealerCommandFromResourceAssembler
{
    public static CreateDealerCommand ToCommandFromResource(CreateDealerResource resource)
    {
        return new CreateDealerCommand(
            resource.ContactFirstName,
            resource.ContactLastName,
            resource.ContactPhone,
            resource.ContactEmail,
            resource.CompanyName,
            resource.City,
            resource.ProvinceOrState,
            resource.CountryOrRegion
        );
    }
}