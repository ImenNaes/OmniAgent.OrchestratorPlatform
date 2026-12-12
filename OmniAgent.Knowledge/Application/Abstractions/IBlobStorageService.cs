public interface IBlobStorageService
{
    Task<Stream> DownloadAsync(string blobName, CancellationToken ct);
}