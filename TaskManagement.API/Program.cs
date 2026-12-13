using System.Text.Json.Serialization;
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

var app = builder.Build();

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
