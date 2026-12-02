using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SolicitorFinder.Api.Data;
using SolicitorFinder.Api.Data.Repositories;
using SolicitorFinder.Api.Services;
using SolicitorFinder.Core.Domain;
using SolicitorFinder.Core.Repositories;
using SolicitorFinder.Core.Scraping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<ISolicitorRepository, SolicitorRepository>();
builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<IScanRunRepository, ScanRunRepository>();
builder.Services.AddScoped<IUnitOfWork>(services => services.GetRequiredService<AppDbContext>());

// Scraping
var scraperOptions = builder.Configuration.GetSection("Scraper").Get<ScraperOptions>() ?? new ScraperOptions();
builder.Services.AddSingleton(scraperOptions);

builder.Services.AddHttpClient<ISearchPageFetcher, SolicitorsComPageFetcher>(client =>
{
    client.BaseAddress = new Uri(scraperOptions.BaseUrl);
    client.DefaultRequestHeaders.UserAgent.ParseAdd(scraperOptions.UserAgent);
});

builder.Services.AddSingleton<ISearchPageParser, SolicitorsComPageParser>();
builder.Services.AddScoped<LocationScraper>();
builder.Services.AddScoped<ScanService>();
builder.Services.AddSingleton<ScanCoordinator>();

// Nightly scan
builder.Services.AddSingleton(builder.Configuration.GetSection("Schedule").Get<ScheduleOptions>() ?? new ScheduleOptions());
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHostedService<NightlyScanService>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// Create or update the database on startup, and add the default locations the first time.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Locations.Any())
    {
        var defaults = app.Configuration.GetSection("DefaultLocations").Get<string[]>() ?? [];
        db.Locations.AddRange(defaults.Select(name => new Location { Name = name }));
        db.SaveChanges();
    }

    // A scan that was running when the app last stopped can never finish, so close it off.
    foreach (var staleRun in db.ScanRuns.Where(run => run.Status == ScanStatus.Running))
    {
        staleRun.Status = ScanStatus.Failed;
        staleRun.Error = "The application stopped while this scan was running.";
        staleRun.CompletedAt = DateTime.UtcNow;
    }

    db.SaveChanges();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

app.MapControllers();

app.Run();
