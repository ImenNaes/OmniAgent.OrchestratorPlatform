using System.Text;
using UglyToad.PdfPig;

namespace OmniAgent.Knowledge.Infrastructure.Storage;
public sealed class PdfExtractionService: IDocumentExtractionService
{
    public Task<string> ExtractAsync(Stream stream, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(stream);
        using var document = PdfDocument.Open(stream);
        var builder = new StringBuilder();
        foreach (var page in document.GetPages())
        {
            ct.ThrowIfCancellationRequested();
            builder.AppendLine(page.Text);
            builder.AppendLine();
        }
        return Task.FromResult(builder.ToString());
    }
}