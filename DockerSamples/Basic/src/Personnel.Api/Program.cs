using Personnel.Api;
using Personnel.Api.Clients;

var builder = WebApplication.CreateBuilder(args);

var serviceUrl = builder.Configuration["PersonnelService:BaseUrl"]
    ?? throw new InvalidOperationException("Setting 'PersonnelService:BaseUrl' is missing.");

builder.Services.AddHttpClient<PersonnelClient>(http =>
{
    http.BaseAddress = new Uri(serviceUrl);
    http.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DownstreamExceptionHandler>();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();
app.MapHealthChecks("/health/live");

app.Run();
