public interface IDocumentExtractionService
{
    Task<string> ExtractAsync(Stream stream, CancellationToken ct);
}