using Microsoft.AspNetCore.Mvc;
using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Application.Models;

namespace OmniAgent.Knowledge.Controllers;

[ApiController]
[Route("api/documents")]
public sealed class DocumentsController
    : ControllerBase
{
    private readonly
        IKnowledgeIngestionService _ingestion;

    public DocumentsController(
        IKnowledgeIngestionService ingestion)
    {
        _ingestion = ingestion;
    }

    [HttpPost("index")]
    public async Task<IActionResult>
        Index(
            KnowledgeDocument document,
            CancellationToken ct)
    {
        await _ingestion
            .IndexDocumentAsync(
                document,
                ct);

        return Accepted();
    }
}