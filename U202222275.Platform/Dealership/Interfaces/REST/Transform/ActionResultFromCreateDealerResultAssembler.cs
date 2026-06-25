using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using U202222275.Platform.Dealership.Application.Errors;
using U202222275.Platform.Dealership.Domain.Model.Aggregates;
using U202222275.Platform.Shared.Application.Model;
using U202222275.Platform.Shared.Resources;
using U202222275.Platform.Shared.Resources.Errors;

namespace U202222275.Platform.Dealership.Interfaces.REST.Transform;

/// <summary>
/// Assembler for converting <see cref="Result{Dealer}"/> to an <see cref="ActionResult"/>.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public static class ActionResultFromCreateDealerResultAssembler
{
    public static ActionResult ToActionResultFromCreateDealerResult(
        Result<Dealer> result,
        ControllerBase controller,
        IStringLocalizer<CommonMessages> commonLocalizer,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        string getDealerByIdActionName)
    {
        if (result.IsSuccess)
        {
            return controller.CreatedAtAction(
                getDealerByIdActionName,
                new { id = result.Value!.Id },
                DealerResourceFromEntityAssembler.ToResourceFromEntity(result.Value));
        }

        return result.Error switch
        {
            CreateDealerError.DuplicateContact =>
                controller.Conflict(new { error = errorLocalizer["Dealer.DuplicateContact"].Value }),

            CreateDealerError.DuplicateCompany =>
                controller.Conflict(new { error = errorLocalizer["Dealer.DuplicateCompany"].Value }),

            CreateDealerError.InvalidEmail =>
                controller.BadRequest(new { error = errorLocalizer["Dealer.InvalidEmail"].Value }),

            CreateDealerError.InvalidPhone =>
                controller.BadRequest(new { error = errorLocalizer["Dealer.InvalidPhone"].Value }),

            _ => controller.Problem(
                title: commonLocalizer["InternalServerError"].Value,
                detail: result.Message,
                statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}