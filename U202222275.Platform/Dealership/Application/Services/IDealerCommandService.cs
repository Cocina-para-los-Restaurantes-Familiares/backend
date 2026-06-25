using U202222275.Platform.Dealership.Domain.Model.Aggregates;
using U202222275.Platform.Dealership.Domain.Model.Commands;
using U202222275.Platform.Shared.Application.Model;

namespace U202222275.Platform.Dealership.Application.Services;

/// <summary>
/// Command service interface for dealer operations.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public interface IDealerCommandService
{
    Task<Result<Dealer>> Handle(CreateDealerCommand command, CancellationToken cancellationToken = default);
}