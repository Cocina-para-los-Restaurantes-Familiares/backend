using U202222275.Platform.Dealership.Domain.Model.Aggregates;
using U202222275.Platform.Dealership.Interfaces.REST.Resources;

namespace U202222275.Platform.Dealership.Interfaces.REST.Transform;

/// <summary>
/// Assembler for converting <see cref="Dealer"/> entity to <see cref="DealerResource"/>.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public static class DealerResourceFromEntityAssembler
{
    public static DealerResource ToResourceFromEntity(Dealer entity)
    {
        return new DealerResource(
            entity.Id,
            entity.DealerId.Value.ToString(),
            entity.ContactName.ToString(),
            entity.ContactEmail.Value,
            entity.ContactPhone.Value,
            entity.CompanyName,
            entity.City,
            entity.ProvinceOrState,
            entity.CountryOrRegion
        );
    }
}