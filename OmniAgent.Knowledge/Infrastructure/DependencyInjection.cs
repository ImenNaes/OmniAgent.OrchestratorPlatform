using OmniAgent.Knowledge.Application.Abstractions;
using OmniAgent.Knowledge.Infrastructure.AI;
using OmniAgent.Knowledge.Infrastructure.Configurations;
using OmniAgent.Knowledge.Infrastructure.Embeddings;
using OmniAgent.Knowledge.Infrastructure.Rag;
using OmniAgent.Knowledge.Infrastructure.Search;
using OmniAgent.Knowledge.Infrastructure.Storage;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<BlobStorageOptions>(configuration.GetSection(BlobStorageOptions.SectionName));
        services.Configure<AzureSearchOptions>(configuration.GetSection(AzureSearchOptions.SectionName));
        services.Configure<FoundryOptions>(configuration.GetSection(FoundryOptions.SectionName));
        services.AddScoped<IBlobStorageService, AzureBlobStorageService>();
        services.AddScoped<IDocumentExtractionService, PdfExtractionService>();
        services.AddScoped<IChunkingService, SemanticChunkingService>();
        services.AddScoped<IEmbeddingService, AzureFoundryEmbeddingService>();
        services.AddScoped<ISearchIndexService, AzureSearchIndexService>();
        services.AddScoped<IRetrievalService, AzureSearchRetrievalService>();
        services.AddScoped<IPromptBuilder, PromptBuilder>();
        services.AddScoped<IChatCompletionService, ClaudeChatCompletionService>();
        services.AddScoped<IKnowledgeIngestionService, KnowledgeIngestionService>();
        services.AddScoped<IRagService, RagService>();
        return services;
    }
}