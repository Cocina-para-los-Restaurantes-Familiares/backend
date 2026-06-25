using Microsoft.EntityFrameworkCore;
using U202222275.Platform.Dealership.Application.Errors;
using U202222275.Platform.Dealership.Application.Services;
using U202222275.Platform.Dealership.Domain.Model.Aggregates;
using U202222275.Platform.Dealership.Domain.Model.Commands;
using U202222275.Platform.Dealership.Domain.Model.ValueObjects;
using U202222275.Platform.Dealership.Domain.Repositories;
using U202222275.Platform.Shared.Application.Model;
using U202222275.Platform.Shared.Domain.Model.ValueObjects;
using U202222275.Platform.Shared.Domain.Repositories;

namespace U202222275.Platform.Dealership.Application.Internal.CommandServices;

/// <summary>
/// Command service implementation for dealer operations.
/// </summary>
/// <param name="dealerRepository">The dealer repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="logger">The logger.</param>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public class DealerCommandService(
    IDealerRepository dealerRepository,
    IUnitOfWork unitOfWork,
    ILogger<DealerCommandService> logger)
    : IDealerCommandService
{
    public async Task<Result<Dealer>> Handle(CreateDealerCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var email = new EmailAddress(command.ContactEmail);
            var phone = new PhoneNumber(command.ContactPhone);

            var duplicateContact = await dealerRepository.ExistsByContactNameAndCompanyAndRegionAsync(
                command.ContactFirstName,
                command.ContactLastName,
                command.CompanyName,
                command.CountryOrRegion,
                cancellationToken);
            
            if (duplicateContact)
            {
                logger.LogWarning("Duplicate dealer contact detected for {FirstName} {LastName}", 
                    command.ContactFirstName, command.ContactLastName);
                return Result<Dealer>.Failure(
                    CreateDealerError.DuplicateContact,
                    "A dealer with the same contact name already exists for this company in this region.");
            }

            var dealerId = NapoleonDealerId.Create();
            var contactName = new DealerContactName(command.ContactFirstName, command.ContactLastName);
            
            var dealer = new Dealer(
                dealerId,
                contactName,
                phone,
                email,
                command.CompanyName,
                command.City,
                command.ProvinceOrState,
                command.CountryOrRegion);

            await dealerRepository.AddAsync(dealer, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);

            logger.LogInformation("Dealer created with ID {DealerId} and Business ID {BusinessId}", 
                dealer.Id, dealer.DealerId);

            return Result<Dealer>.Success(dealer);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Validation error creating dealer");
            var error = ex.Message.Contains("email", StringComparison.OrdinalIgnoreCase)
                ? CreateDealerError.InvalidEmail
                : ex.Message.Contains("phone", StringComparison.OrdinalIgnoreCase)
                    ? CreateDealerError.InvalidPhone
                    : CreateDealerError.UnexpectedError;
            return Result<Dealer>.Failure(error, ex.Message);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database error creating dealer");
            return Result<Dealer>.Failure(CreateDealerError.UnexpectedError, "Database error occurred.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error creating dealer");
            return Result<Dealer>.Failure(CreateDealerError.UnexpectedError, ex.Message);
        }
    }
}