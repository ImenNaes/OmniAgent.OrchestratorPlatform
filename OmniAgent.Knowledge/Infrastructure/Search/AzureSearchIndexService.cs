using Azure;
using Azure.Search.Documents;
using Microsoft.Extensions.Options;
using OmniAgent.Knowledge.Application.Models;
using OmniAgent.Knowledge.Infrastructure.Configurations;

namespace OmniAgent.Knowledge.Infrastructure.Search;
public sealed class AzureSearchIndexService : ISearchIndexService
{
    private readonly SearchClient _client;
    public AzureSearchIndexService(IOptions<AzureSearchOptions> options)
    {
        var settings = options.Value;
        _client =
            new SearchClient(
                new Uri(settings.Endpoint),
                settings.IndexName,
                new AzureKeyCredential(
                    settings.ApiKey));
    }

    public async Task IndexAsync(IReadOnlyCollection<KnowledgeChunk> chunks, CancellationToken ct)
    {
        if (chunks.Count == 0)
            return;

        await _client.UploadDocumentsAsync(chunks, cancellationToken: ct);
    }
}
