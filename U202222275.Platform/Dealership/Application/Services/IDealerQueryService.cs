using U202222275.Platform.Dealership.Domain.Model.Aggregates;
using U202222275.Platform.Dealership.Domain.Model.Queries;

namespace U202222275.Platform.Dealership.Application.Services;

/// <summary>
/// Query service interface for dealer read operations.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public interface IDealerQueryService
{
    /// <summary>
    /// Handles the query to get a dealer by ID.
    /// </summary>
    /// <param name="query">The query containing the dealer ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The dealer if found, otherwise null.</returns>
    Task<Dealer?> Handle(GetDealerByIdQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Handles the query to get all dealers.
    /// </summary>
    /// <param name="query">The query to get all dealers.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of all dealers.</returns>
    Task<IEnumerable<Dealer>> Handle(GetAllDealersQuery query, CancellationToken cancellationToken = default);
}