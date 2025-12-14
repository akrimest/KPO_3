using Serilog;
using FileAnalysisService.Data;
using FileAnalysisService.Services;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.Extensions.Http;
using System.Net.Http;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/file-analysis-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddDbContext<AnalysisContext>(options =>
{
    var dbPath = "Data/analysis.db";
    Directory.CreateDirectory(Path.GetDirectoryName(dbPath) ?? "Data");
    options.UseSqlite($"Data Source={dbPath}");
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "File Analysis Service",
        Version = "v1",
    });
});

var retryPolicy = HttpPolicyExtensions
    .HandleTransientHttpError()
    .OrResult(msg => !msg.IsSuccessStatusCode)
    .WaitAndRetryAsync(
        retryCount: 3,
        sleepDurationProvider: retryAttempt => TimeSpan.FromMilliseconds(100 * Math.Pow(2, retryAttempt)));

builder.Services.AddHttpClient<IFileStoringServiceClient, FileStoringServiceClient>()
    .ConfigureHttpClient(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["Services:FileStoringService:Url"] ?? "http://file-storing-service:5001");
        client.Timeout = TimeSpan.FromSeconds(30);
    })
    .AddPolicyHandler(retryPolicy);

builder.Services.AddScoped<IPlagiarismAnalyzer, PlagiarismAnalyzer>();
builder.Services.AddScoped<IAnalysisService, AnalysisService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AnalysisContext>();
    dbContext.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "File Analysis Service v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "FileAnalysisService" }));

app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapControllers();

try
{
    Log.Information("File Analysis Service starting...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "File Analysis Service failed to start");
}
finally
{
    Log.CloseAndFlush();
}
