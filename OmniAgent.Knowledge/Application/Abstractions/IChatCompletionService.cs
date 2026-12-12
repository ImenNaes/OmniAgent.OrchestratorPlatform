namespace OmniAgent.Knowledge.Application.Abstractions;
public interface IChatCompletionService
{
    Task<string> GenerateAsync(string prompt, CancellationToken ct);
}