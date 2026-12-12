using OmniAgent.Knowledge.Application.Models;

namespace OmniAgent.Knowledge.Application.Abstractions;
public interface IKnowledgeIngestionService
{
    Task IndexDocumentAsync(KnowledgeDocument document, CancellationToken ct);
}