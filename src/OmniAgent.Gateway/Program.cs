using OmniAgent.Gateway.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpClient<IOrchestratorClient, OrchestratorClient>(client =>
{
    // client.BaseAddress = new Uri(builder.Configuration["Orchestrator:BaseUrl"]!);
    client.BaseAddress = new Uri("http://localhost:5098");
});
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.MapGet("/healthy", () => "Gateway running");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapSwagger();
}
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
