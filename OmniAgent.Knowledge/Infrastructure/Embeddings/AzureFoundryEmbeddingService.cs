using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;
using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Infrastructure.Configurations;

namespace OmniAgent.Knowledge.Infrastructure.Embeddings;

public sealed class AzureFoundryEmbeddingService : IEmbeddingService
{
    private readonly AzureOpenAIClient _client;
    private readonly FoundryOptions _options;

    public AzureFoundryEmbeddingService(
        IOptions<FoundryOptions> options)
    {
        _options = options.Value;

        _client =
            new AzureOpenAIClient(
                new Uri(_options.Endpoint),
                new AzureKeyCredential(
                    _options.ApiKey));
    }

    public async Task<float[]>
        GenerateEmbeddingAsync(
            string content,
            CancellationToken ct)
    {
        var embeddingClient = _client.GetEmbeddingClient(_options.EmbeddingDeployment);

        var response = await embeddingClient.GenerateEmbeddingAsync(
            content,
            new EmbeddingGenerationOptions(),
            ct);

        return response.Value.ToFloats().ToArray();
    }
}