using OmniAgent.HR.Infrastructure;
using OmniAgent.Shared.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.Configure<AISettings>(builder.Configuration.GetSection("AI"));
//builder.Services.AddSingleton(sp =>
//{
//    var ai = sp.GetRequiredService<IOptions<AISettings>>().Value;

//    return new SearchClient(
//        new Uri(ai.SearchAI.Endpoint!),
//        ai.SearchAI.Index!,
//        new AzureKeyCredential(ai.SearchAI.Key!)
//    );
//});

//builder.Services.AddSingleton(sp =>
//{
//    var ai = sp.GetRequiredService<IOptions<AISettings>>().Value;

//    return new AzureOpenAIClient(
//        new Uri(ai.OpenAI.Endpoint!),
//        new AzureKeyCredential(ai.OpenAI.Key!)
//    );
//});


////// DbContext + Repository
//// DbContext
//builder.Services.AddDbContext<HrDbContext>(options =>
//{
//    // Récupère la chaîne de connexion comme string
//    // Utilisez GetConnectionString si vous avez défini la connexion dans "ConnectionStrings"
//    var connstring = builder.Configuration.GetConnectionString("HrDatabase:ConnectionString")
//                     ?? builder.Configuration.GetSection("HrDatabase:ConnectionString").Value!;

//    options.UseSqlServer(connstring);
//});

// Azure AI Search
//builder.Services.AddSingleton(_ =>
//{
//    var endpoint = new Uri(builder.Configuration["Search:Endpoint"]!);
//    var index = builder.Configuration["Search:Index"]!;
//    var key = new AzureKeyCredential(builder.Configuration["Search:Key"]!);
//    return new SearchClient(endpoint, index, key);
//});

//builder.Services.AddSingleton(_ =>
//{
//    var endpoint = new Uri("https://omniagent-search.search.windows.net");
//    var index = "intent-rh-index";
//    var key = new AzureKeyCredential("X23hRye4XisbnnzqiRNGJP7l1AYGcZiLu7iaJR57N4AzSeA6b52d");
//    return new SearchClient(endpoint, index, key);
//});

// Azure OpenAI
//builder.Services.AddSingleton(_ =>
//{
//    var endpoint = new Uri(builder.Configuration["OpenAI:Endpoint"]!);
//    var key = new AzureKeyCredential(builder.Configuration["OpenAI:Key"]!);
//    return new Azure(endpoint, key);
//});
//builder.Services.AddSingleton(_ =>
//{
//    var endpoint = new Uri("https://naesimen1-0623-resource.services.ai.azure.com");
//    var key = new AzureKeyCredential("Dzzd2rruYRyTWk3cPjSVYgi7k7pu7Yq2SxNxzewS1GW9XOxzC5XYJQQJ99CGACfhMk5XJ3w3AAAAACOGbGcG");

//    return new AzureOpenAIClient(endpoint, key);
//});

//// Azure OpenAI client (LLM)
//builder.Services.AddSingleton<IAzureOpenAiClient, AzureOpenAiClient>();

// Repository métier RH (SIRH interne)

//// RAG RH (Azure AI Search)
//builder.Services.AddScoped<IHrKnowledgeStore, HrKnowledgeStore>();




//Version propre
builder.Services.AddMediatR(static cfg =>
{
    cfg.RegisterServicesFromAssembly(
        typeof(Program).Assembly);
});

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.UseGlobalExceptionHandling();

app.MapControllers();

app.Run();
