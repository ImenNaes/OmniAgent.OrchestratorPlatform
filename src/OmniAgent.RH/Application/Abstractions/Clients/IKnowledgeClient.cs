namespace OmniAgent.HR.Application.Abstractions;
public interface IKnowledgeClient
{
    Task<RagAnswer>
        AskAsync(
            string question,
            CancellationToken ct);
}