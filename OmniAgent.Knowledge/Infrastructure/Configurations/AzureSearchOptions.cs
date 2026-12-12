namespace OmniAgent.Knowledge.Infrastructure.Configurations;

public sealed class AzureSearchOptions
{
    public const string SectionName = "AzureSearch";
    public string Endpoint { get; init; } = string.Empty;
    public string ApiKey { get; init; } = string.Empty;
    public string IndexName { get; init; } = string.Empty;
}