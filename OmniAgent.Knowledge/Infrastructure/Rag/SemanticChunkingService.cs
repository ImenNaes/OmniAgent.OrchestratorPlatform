using OmniAgent.Knowledge.Application.Models;
using System.Text;
namespace OmniAgent.Knowledge.Infrastructure.Rag;
public sealed class SemanticChunkingService: IChunkingService
{
    private const int MaxChunkSize = 1500;
    public IReadOnlyCollection<KnowledgeChunk> Split(KnowledgeDocument document, string content)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (string.IsNullOrWhiteSpace(content))
            return [];

        var chunks = new List<KnowledgeChunk>();
        var paragraphs = content.Split(["\r\n\r\n", "\n\n"], StringSplitOptions.RemoveEmptyEntries);
        var currentChunk = new StringBuilder();
        var chunkNumber = 1;
        foreach (var paragraph in paragraphs)
        {
            if (currentChunk.Length + paragraph.Length > MaxChunkSize)
            {
                AddChunk();
                currentChunk.Clear();
            }
            currentChunk.AppendLine(paragraph);
            currentChunk.AppendLine();
        }
        if (currentChunk.Length > 0)
            AddChunk();

        return chunks;
        void AddChunk()
        {
            chunks.Add(
                new KnowledgeChunk
                {
                    DocumentId = document.Id,
                    FileName = document.FileName,
                    ChunkNumber = chunkNumber++,
                    Content = currentChunk.ToString()
                });
        }
    }
}