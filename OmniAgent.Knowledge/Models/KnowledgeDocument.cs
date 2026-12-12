namespace OmniAgent.Knowledge.Application.Models;
public sealed class KnowledgeDocument
{
    public Guid Id { get; init; }
    public required string FileName
    {
        get;
        init;
    }

    public required string BlobPath
    {
        get;
        init;
    }

    public required string Domain
    {
        get;
        init;
    }

    public DateTime CreatedAtUtc
    {
        get;
        init;
    }
}