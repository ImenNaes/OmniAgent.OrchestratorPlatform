using OmniAgent.Knowledge.Application.Models;

public interface IChunkingService
{
    IReadOnlyCollection<KnowledgeChunk> Split(KnowledgeDocument document, string content);
}