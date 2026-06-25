using U202222275.Platform.Dealership.Application.Services;
using U202222275.Platform.Dealership.Domain.Model.Aggregates;
using U202222275.Platform.Dealership.Domain.Model.Queries;
using U202222275.Platform.Dealership.Domain.Repositories;

namespace U202222275.Platform.Dealership.Application.Internal.QueryServices;

/// <summary>
/// Query service implementation for dealer read operations.
/// </summary>
/// <param name="dealerRepository">The dealer repository.</param>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public class DealerQueryService(IDealerRepository dealerRepository) : IDealerQueryService
{
    public async Task<Dealer?> Handle(GetDealerByIdQuery query, CancellationToken cancellationToken = default)
        => await dealerRepository.FindByIdAsync(query.Id, cancellationToken);

    public async Task<IEnumerable<Dealer>> Handle(GetAllDealersQuery query, CancellationToken cancellationToken = default)
        => await dealerRepository.ListAsync(cancellationToken);
}