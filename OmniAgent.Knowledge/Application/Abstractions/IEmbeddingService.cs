namespace OmniAgent.Knowledge.Application.Abstractions;
public interface IEmbeddingService
{
    Task<float[]> GenerateEmbeddingAsync(string content, CancellationToken ct);
}