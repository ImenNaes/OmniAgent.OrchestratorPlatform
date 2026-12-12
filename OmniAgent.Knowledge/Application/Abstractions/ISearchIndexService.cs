using OmniAgent.Knowledge.Application.Models;

public interface ISearchIndexService
{
    Task IndexAsync(IReadOnlyCollection<KnowledgeChunk> chunks, CancellationToken ct);
}