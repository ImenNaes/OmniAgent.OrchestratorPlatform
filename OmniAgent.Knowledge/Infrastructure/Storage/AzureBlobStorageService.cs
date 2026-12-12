using Azure.Storage.Blobs;

namespace OmniAgent.Knowledge.Infrastructure.Storage;
public sealed class AzureBlobStorageService: IBlobStorageService
{
    private readonly BlobContainerClient _container;
    public AzureBlobStorageService(BlobContainerClient container)
    {
        _container = container;
    }
    public async Task<Stream> DownloadAsync(string blobPath, CancellationToken ct)
    {
        var blob = _container.GetBlobClient(blobPath);
        var response = await blob.DownloadStreamingAsync(cancellationToken: ct);
        return response.Value.Content;
    }
}