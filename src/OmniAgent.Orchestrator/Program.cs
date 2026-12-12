using Azure;
using Azure.AI.OpenAI;
using OmniAgent.Orchestrator.HttpClients;
using OmniAgent.Orchestrator.Services;
using OmniAgent.Orchestrator.Services.Implementations;
using OmniAgent.Orchestrator.Services.Interfaces;
using OmniAgent.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Services.AddControllers();
// Azure OpenAI (embeddings)

//builder.Services.AddSingleton(_ =>
//{
//    var endpoint = new Uri(builder.Configuration["OpenAI:Endpoint"]!);
//    var key = new AzureKeyCredential(builder.Configuration["OpenAI:Key"]!);

//    return new AzureOpenAIClient(endpoint, key);
//});

builder.Services.AddSingleton(_ =>
{
    var endpoint = new Uri("https://naesimen1-0623-resource.services.ai.azure.com");
    var key = new AzureKeyCredential("Dzzd2rruYRyTWk3cPjSVYgi7k7pu7Yq2SxNxzewS1GW9XOxzC5XYJQQJ99CGACfhMk5XJ3w3AAAAACOGbGcG");

    return new AzureOpenAIClient(endpoint, key);
});

builder.Services.AddSingleton<EmbeddingService>();

// Azure AI Search (index des domaines)
//builder.Services.AddSingleton(_ =>
//{
//    var endpoint = new Uri(builder.Configuration["Search:Endpoint"]!);
//    var index = builder.Configuration["Search:IntentIndex"]!;
//    var key = new AzureKeyCredential(builder.Configuration["Search:Key"]!);
//    return new SearchClient(endpoint, index, key);
//});


//builder.Services.AddSingleton(_ =>
//{
//    var endpoint = new Uri("https://omniagent-search.search.windows.net");
//    var index = "intent-classifier-index";
//    var key = new AzureKeyCredential("X23hRye4XisbnnzqiRNGJP7l1AYGcZiLu7iaJR57N4AzSeA6b52d");
//    return new SearchClient(endpoint, index, key);
//});
// Intent classifier → embeddings + Azure Search
builder.Services.AddScoped<IIntentClassifier, EmbeddingsIntentClassifier>();

// LlmRouter + DomainClientFactory + ChatOrchestrator (inchangés)
builder.Services.AddSingleton<ILlmRouter, LlmRouter>();

//builder.Services.AddHttpClient("RhService", client =>
//{
//    client.BaseAddress = new Uri(builder.Configuration["Domains:RH:BaseUrl"]!);
//});
//builder.Services.AddHttpClient("FinanceService", client =>
//{
//    client.BaseAddress = new Uri(builder.Configuration["Domains:Finance:BaseUrl"]!);
//});
//builder.Services.AddHttpClient("ItService", client =>
//{
//    client.BaseAddress = new Uri(builder.Configuration["Domains:IT:BaseUrl"]!);
//});
builder.Services.AddScoped<ILlmRouter, LlmRouter>();
builder.Services.AddScoped<IChatOrchestrator, ChatOrchestrator>();
builder.Services.AddSingleton<IDomainClientFactory, DomainClientFactory>();

builder.Services.AddHttpClient<IChatOrchestrator, ChatOrchestrator>("RH", c => c.BaseAddress = new Uri("http://localhost:5003"));
//builder.Services.AddHttpClient("RH", c => c.BaseAddress = new Uri(builder.Configuration["Services:RH"]!));
builder.Services.AddHttpClient("Finance", c => c.BaseAddress = new Uri("http://localhost:5285"));
//builder.Services.AddHttpClient("Finance", c => c.BaseAddress = new Uri(builder.Configuration["Services:Finance"]!));
builder.Services.AddHttpClient("IT", c => c.BaseAddress = new Uri("http://localhost:5079"));
//builder.Services.AddHttpClient("IT", c => c.BaseAddress = new Uri(builder.Configuration["Services:IT"]!));

var app = builder.Build();
app.UseGlobalExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
