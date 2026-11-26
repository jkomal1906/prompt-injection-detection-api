
using System.Text.Json.Serialization;
using PromptInjectionDetection.BLL.Interfaces;
using PromptInjectionDetection.BLL.Services;
using PromptInjectionDetection.DAL.AI.Gemini;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add controllers and JSON configuration
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

// Register BLL service
builder.Services.AddScoped<
    IPromptDetectionService,
    PromptDetectionService>();

// Configure Gemini options
builder.Services.Configure<GeminiOptions>(
    builder.Configuration.GetSection(
        GeminiOptions.SectionName));

// Register Gemini HTTP client and analyzer
builder.Services.AddHttpClient<
    IGeminiPromptAnalyzer,
    GeminiPromptAnalyzer>();

// Register health checks
builder.Services.AddHealthChecks();

// OpenAPI configuration
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    // Generate OpenAPI document
    app.MapOpenApi();

    // Configure Swagger UI
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Prompt Injection Detection API v1");

        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Map all controller endpoints
app.MapControllers();

// Health-check endpoint
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = report.Status.ToString()
        };

        await context.Response.WriteAsJsonAsync(response);
    }
});

// Redirect root URL to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();

app.Run();
