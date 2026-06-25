using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using U202222275.Platform.Dealership.Application.Services;
using U202222275.Platform.Dealership.Domain.Model.Queries;
using U202222275.Platform.Dealership.Interfaces.REST.Resources;
using U202222275.Platform.Dealership.Interfaces.REST.Transform;
using U202222275.Platform.Shared.Resources;
using U202222275.Platform.Shared.Resources.Errors;
using Swashbuckle.AspNetCore.Annotations;

namespace U202222275.Platform.Dealership.Interfaces.REST;

/// <summary>
/// Dealers API controller.
/// </summary>
/// <param name="dealerCommandService">The dealer command service.</param>
/// <param name="dealerQueryService">The dealer query service.</param>
/// <param name="commonLocalizer">The localizer for common messages.</param>
/// <param name="errorLocalizer">The localizer for error messages.</param>
/// <param name="logger">The logger.</param>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Dealership")]
public class DealersController(
    IDealerCommandService dealerCommandService,
    IDealerQueryService dealerQueryService,
    IStringLocalizer<CommonMessages> commonLocalizer,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ILogger<DealersController> logger)
    : ControllerBase
{
    [HttpPost]
    [SwaggerOperation(
        Summary = "Creates a new dealer",
        Description = "Registers a new dealer in the Napoleon system. Validates email, phone, and duplicate business rules.",
        OperationId = "CreateDealer")]
    [SwaggerResponse(201, "Dealer created successfully", typeof(DealerResource))]
    [SwaggerResponse(400, "Invalid request data", typeof(ProblemDetails))]
    [SwaggerResponse(409, "Conflict - duplicate dealer", typeof(ProblemDetails))]
    [SwaggerResponse(500, "Unexpected server error", typeof(ProblemDetails))]
    public async Task<ActionResult> CreateDealer(
        [FromBody] CreateDealerResource resource,
        CancellationToken cancellationToken)
    {
        try
        {
            var command = CreateDealerCommandFromResourceAssembler.ToCommandFromResource(resource);
            var result = await dealerCommandService.Handle(command, cancellationToken);
            
            return ActionResultFromCreateDealerResultAssembler.ToActionResultFromCreateDealerResult(
                result,
                this,
                commonLocalizer,
                errorLocalizer,
                nameof(GetDealerById));
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Validation failed while creating dealer");
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while creating dealer");
            return Problem(
                title: commonLocalizer["InternalServerError"].Value,
                detail: "An unexpected error occurred while creating the dealer.",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = "Gets a dealer by id", OperationId = "GetDealerById")]
    [SwaggerResponse(200, "Dealer found", typeof(DealerResource))]
    [SwaggerResponse(404, "Dealer not found")]
    public async Task<ActionResult> GetDealerById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetDealerByIdQuery(id);
            var dealer = await dealerQueryService.Handle(query, cancellationToken);
            if (dealer is null)
                return NotFound(new { error = "Dealer not found." });

            var resource = DealerResourceFromEntityAssembler.ToResourceFromEntity(dealer);
            return Ok(resource);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while retrieving dealer with id {DealerId}", id);
            return Problem(
                title: commonLocalizer["InternalServerError"].Value,
                detail: "An unexpected error occurred while retrieving the dealer.",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet]
    [SwaggerOperation(Summary = "Gets all dealers", OperationId = "GetAllDealers")]
    [SwaggerResponse(200, "List of all dealers", typeof(IEnumerable<DealerResource>))]
    public async Task<ActionResult<IEnumerable<DealerResource>>> GetAllDealers(CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetAllDealersQuery();
            var dealers = await dealerQueryService.Handle(query, cancellationToken);
            var resources = dealers.Select(DealerResourceFromEntityAssembler.ToResourceFromEntity);
            return Ok(resources);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while retrieving all dealers");
            return Problem(
                title: commonLocalizer["InternalServerError"].Value,
                detail: "An unexpected error occurred while retrieving dealers.",
                statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}