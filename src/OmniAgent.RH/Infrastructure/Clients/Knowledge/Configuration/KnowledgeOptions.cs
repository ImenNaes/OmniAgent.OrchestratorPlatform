namespace OmniAgent.HR.Infrastructure.Clients.Knowledge.Configuration;

public sealed class KnowledgeOptions
{
    public const string SectionName =
        "Knowledge";

    public string BaseUrl
    {
        get;
        init;
    }
    = string.Empty;
}