using OmniAgent.Knowledge.Application.Models;

public interface IDocumentIndexingService
{
    Task IndexAsync(KnowledgeDocument document, CancellationToken ct);
}