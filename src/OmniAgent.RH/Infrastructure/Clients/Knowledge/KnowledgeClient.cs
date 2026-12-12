using Microsoft.Extensions.Options;
using OmniAgent.HR.Application.Abstractions;
using OmniAgent.HR.Infrastructure.Clients.Knowledge.Configuration;

namespace OmniAgent.HR.Infrastructure.Clients.Knowledge;
public sealed class KnowledgeClient: IKnowledgeClient
{
    private readonly HttpClient _httpClient;
    public KnowledgeClient(
        HttpClient httpClient,
        IOptions<KnowledgeOptions> options)
    {
        _httpClient = httpClient;

        _httpClient.BaseAddress =
            new Uri(
                options.Value.BaseUrl);
    }

    public async Task<RagAnswer>
        AskAsync(
            string question,
            CancellationToken ct)
    {
        var request =
            new RagQuestion(
                Guid.Empty,
                question);

        var response =
            await _httpClient
                .PostAsJsonAsync(
                    "/api/rag/ask",
                    request,
                    ct);

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<RagAnswer>(
                ct)
            ?? throw new InvalidOperationException(
                "Knowledge API returned null response.");
    }
}
