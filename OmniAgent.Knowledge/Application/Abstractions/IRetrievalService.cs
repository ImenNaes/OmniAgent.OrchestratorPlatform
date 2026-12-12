using OmniAgent.Knowledge.Application.Models;

namespace OmniAgent.Knowledge.Application.Abstractions;
public interface IRetrievalService
{
    Task<IReadOnlyCollection<KnowledgeChunk>> RetrieveAsync(RagQuestion question, CancellationToken ct);
}