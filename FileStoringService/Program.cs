using Serilog;
using FileStoringService.Data;
using FileStoringService.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/file-storing-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50L * 1024 * 1024;
});

builder.Services.AddDbContext<FileStoringContext>(options =>
{
    var dbPath = "Data/filestore.db";
    Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
    options.UseSqlite($"Data Source={dbPath}");
});

builder.Services.AddScoped<IFileStoringService, FileStoringService.Services.FileStoringService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "File Storing Service",
        Version = "v1",
        Description = "Сервис хранения и выдачи файлов"
    });
});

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
    var db = scope.ServiceProvider.GetRequiredService<FileStoringContext>();
    db.Database.EnsureCreated();
    Log.Information("База FileStoringService инициализирована");
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "File Storing Service v1");
    c.RoutePrefix = "swagger";
});

app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "FileStoringService" }));

app.MapGet("/", () => Results.Redirect("/swagger"));

try
{
    Log.Information("File Storing Service запускается...");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "File Storing Service завершился с ошибкой");
}
finally
{
    Log.CloseAndFlush();
}
