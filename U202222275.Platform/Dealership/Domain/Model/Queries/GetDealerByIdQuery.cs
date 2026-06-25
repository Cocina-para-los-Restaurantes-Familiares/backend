namespace U202222275.Platform.Dealership.Domain.Model.Queries;

/// <summary>
/// Query to retrieve a dealer by its database ID.
/// </summary>
/// <param name="Id">The dealer ID.</param>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public record GetDealerByIdQuery(int Id);