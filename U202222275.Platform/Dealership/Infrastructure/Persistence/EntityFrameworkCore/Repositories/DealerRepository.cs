using Microsoft.EntityFrameworkCore;
using U202222275.Platform.Dealership.Domain.Model.Aggregates;
using U202222275.Platform.Dealership.Domain.Repositories;
using U202222275.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using U202222275.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace U202222275.Platform.Dealership.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
/// Repository implementation for Dealer aggregate root.
/// </summary>
/// <param name="context">The database context.</param>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public class DealerRepository(AppDbContext context) : BaseRepository<Dealer>(context), IDealerRepository
{
    public async Task<bool> ExistsByContactNameAndCompanyAndRegionAsync(
        string firstName,
        string lastName,
        string companyName,
        string countryOrRegion,
        CancellationToken cancellationToken = default)
    {
        return await Context.Set<Dealer>()
            .AnyAsync(d => 
                    d.ContactName.FirstName == firstName &&
                    d.ContactName.LastName == lastName &&
                    d.CompanyName == companyName &&
                    d.CountryOrRegion == countryOrRegion,
                cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Dealer>()
            .AnyAsync(d => d.ContactEmail.Value == email, cancellationToken);
    }

    public async Task<bool> ExistsByPhoneAsync(string phone, CancellationToken cancellationToken = default)
    {
        return await Context.Set<Dealer>()
            .AnyAsync(d => d.ContactPhone.Value == phone, cancellationToken);
    }
}