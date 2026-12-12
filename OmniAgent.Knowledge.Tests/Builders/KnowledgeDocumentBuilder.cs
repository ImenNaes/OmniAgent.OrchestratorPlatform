using OmniAgent.Knowledge.Application.Models;

namespace OmniAgent.Knowledge.Tests.Builders;
public sealed class KnowledgeDocumentBuilder
{
    public KnowledgeDocument Build()
    {
        return new KnowledgeDocument
        {
            Id = Guid.NewGuid(),
            FileName = "Policy.pdf",
            BlobPath = "documents/hr/policy.pdf",
            Domain = "HR",
            CreatedAtUtc = DateTime.UtcNow
        };
    }
}