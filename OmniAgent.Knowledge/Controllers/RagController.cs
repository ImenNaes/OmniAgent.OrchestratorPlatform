using Microsoft.AspNetCore.Mvc;
using OmniAgent.Knowledge.Application.Abstractions;

namespace OmniAgent.Knowledge.Controllers;

[ApiController]
[Route("api/rag")]
public sealed class RagController
    : ControllerBase
{
    private readonly IRagService _rag;

    public RagController(
        IRagService rag)
    {
        _rag = rag;
    }

    [HttpPost("ask")]
    public async Task<IActionResult>
        Ask(
            RagQuestion question,
            CancellationToken ct)
    {
        var result =
            await _rag.GenerateAsync(
                question,
                ct);

        return Ok(result);
    }
}