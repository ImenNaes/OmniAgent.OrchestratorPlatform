namespace OmniAgent.Knowledge.Application.Abstractions;
public interface IRagService
{
    Task<RagAnswer> GenerateAsync(RagQuestion question, CancellationToken ct);
}