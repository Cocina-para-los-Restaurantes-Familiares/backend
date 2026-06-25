using U202222275.Platform.Dealership.Domain.Model.Aggregates;
using U202222275.Platform.Shared.Domain.Repositories;

namespace U202222275.Platform.Dealership.Domain.Repositories;

/// <summary>
/// Repository interface for Dealer aggregate root.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public interface IDealerRepository : IBaseRepository<Dealer>
{
    Task<bool> ExistsByContactNameAndCompanyAndRegionAsync(
        string firstName,
        string lastName,
        string companyName,
        string countryOrRegion,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExistsByPhoneAsync(string phone, CancellationToken cancellationToken = default);
}