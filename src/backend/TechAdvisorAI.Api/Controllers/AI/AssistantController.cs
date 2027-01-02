using Microsoft.AspNetCore.Mvc;
using TechAdvisorAI.Api.Contracts.AI;
using TechAdvisorAI.Application.Assistant.Queries.AskAssistant;
using TechAdvisorAI.Application.Common.Interfaces;

namespace TechAdvisorAI.Api.Controllers.AI;

[ApiController]
[Route("api/assistant")]
public sealed class AssistantController(
    IQueryHandler<AskAssistantQuery, AskAssistantResponse> handler)
    : ControllerBase
{

    [HttpPost("ask")]
    [ProducesResponseType(StatusCodes.Status200OK,  Type = typeof(AskAssistantResponse))]
    [ProducesResponseType(StatusCodes.Status400BadRequest,  Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status502BadGateway,  Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable,  Type = typeof(ProblemDetails))]
    [ProducesResponseType(StatusCodes.Status504GatewayTimeout,  Type = typeof(ProblemDetails))]
    public async Task<ActionResult<AskAssistantResponse>> Ask(
        [FromBody] AskAssistantRequest request, CancellationToken cancellationToken)
    {
        var query = new AskAssistantQuery(request.Question);
        
        var response = await handler.HandleAsync(query, cancellationToken);
        return Ok(response);
    }
}