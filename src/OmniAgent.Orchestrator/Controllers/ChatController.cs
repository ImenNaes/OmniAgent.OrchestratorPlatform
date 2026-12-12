using Microsoft.AspNetCore.Mvc;
using OmniAgent.Orchestrator.Services.Interfaces;
using OmniAgent.Shared.Contracts;

namespace OmniAgent.Orchestrator.Controllers
{
    [ApiController]
    [Route("api/chat/")]
    public class ChatController : ControllerBase
    {
        private readonly IChatOrchestrator _orchestrator;
        public ChatController(IChatOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        [HttpPost("ask")]
        public async Task<ActionResult<ChatResponse>> PostAsync([FromBody] ChatRequest request, CancellationToken ct)
        {
            var response = await _orchestrator.HandleAsync(request, ct);
            return Ok(response);
        }
    }
}
