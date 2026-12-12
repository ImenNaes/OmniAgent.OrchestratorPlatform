using Microsoft.AspNetCore.Mvc;
using OmniAgent.Gateway.Services;
using OmniAgent.Shared.Contracts;

namespace OmniAgent.Gateway.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IOrchestratorClient _client;
        public ChatController(IOrchestratorClient client)
        {
            _client = client;
        }

        [HttpPost]
        public async Task<ActionResult<ChatResponse>> PostAsync([FromBody] ChatRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Question))
                return BadRequest("Veuillez saisir un message.");

            var response = await _client.SendAsync(request, ct);
            return Ok(response);
        }
    }
}
