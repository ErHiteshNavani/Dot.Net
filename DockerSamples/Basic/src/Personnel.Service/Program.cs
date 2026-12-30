using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Personnel.Service;
using Personnel.Service.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Personnel")
    ?? throw new InvalidOperationException("Connection string 'Personnel' is missing.");

builder.Services.AddDbContext<PersonnelDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ConstraintExceptionHandler>();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<PersonnelDbContext>(tags: ["ready"]);

var app = builder.Build();

// SQLite creates the file but not its folder.
var databaseFolder = Path.GetDirectoryName(new SqliteConnectionStringBuilder(connectionString).DataSource);
if (!string.IsNullOrEmpty(databaseFolder))
{
    Directory.CreateDirectory(databaseFolder);
}

using (var scope = app.Services.CreateScope())
{
    // Creates the schema on first start. It does not upgrade an existing database;
    // switch to EF Core migrations once the model starts to change.
    scope.ServiceProvider.GetRequiredService<PersonnelDbContext>().Database.EnsureCreated();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapControllers();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") });

app.Run();
