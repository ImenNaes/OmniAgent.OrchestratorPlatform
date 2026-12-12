namespace OmniAgent.Knowledge.Infrastructure.Configurations;
public sealed class BlobStorageOptions
{
    public const string SectionName = "AzureBlob";
    public string ConnectionString { get; init; } = string.Empty;
    public string ContainerName { get; init; } = string.Empty;
}