using MediatR;
using Microsoft.AspNetCore.Mvc;
using OmniAgent.HR.Application.Commands.AskChat;
using OmniAgent.Shared.Contracts;

namespace OmniAgent.RH.API.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        //private readonly IHrAgent _agent;
        //public ChatController(IHrAgent agent) => _agent = agent;

        //[HttpPost("ask")]
        //public async Task<ActionResult<ChatResponse>> AskAsync([FromBody] ChatRequest request, CancellationToken ct)
        //{
        //    var response = await _agent.AskAsync(request, ct);
        //    return Ok(response);
        //}

        private readonly IMediator _mediator;
        public ChatController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            var result =
                await _mediator.Send(
                    new AskChatCommand(
                        request.UserId,
                        request.Question));

            return Ok(result);
        }
    }
}
