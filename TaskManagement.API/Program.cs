using System.Text.Json.Serialization;
using TaskManagement.API.ErrorHandling;
using TaskManagement.Application;
using TaskManagement.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication(builder.Configuration["MediatR:LicenseKey"])
    .AddInfrastructure(builder.Configuration);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Dokumenti OpenAPI lexon këto opsione JSON, që enum-et të shfaqen si tekst (Low/Medium/High)
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();

// ProblemDetails (RFC 9457) për çdo gabim, me traceId për debug
builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler(new ExceptionHandlerOptions
{
    // Gabimet e pritshme (validim, rregull biznesi) s'janë "errors" të serverit: mos i logo si të tilla.
    // Çdo exception tjetër logohet i plotë, me stack trace.
    SuppressDiagnosticsCallback = context =>
        context.Exception is FluentValidation.ValidationException or TaskManagement.Domain.Exceptions.DomainException
});
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // Dokumenti OpenAPI gjenerohet nga ASP.NET Core në /openapi/v1.json
    app.MapOpenApi();

    // Swagger UI e lexon atë dokument dhe e shfaq në /swagger
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "TaskManagement API v1");
        options.DocumentTitle = "TaskManagement API";
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
