using Bim.Synapta.Ehr.Api.Utilities.Extensions;
using Bim.Synapta.Ehr.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add Infrastructure services (DbContext, Repositories, etc.)
builder.Services.AddInfrastructure(builder.Configuration);
var configuration = builder.Configuration;
// Add services to the container.
builder.Services.AddControllers();
builder.Services.ConfigureServiceCollections();
builder.Services.ConfigureAuth(configuration);
builder.Services.ConfigureMediateR();
builder.Services.ConfigureAuditlog(configuration);
builder.Services.AddAuthorization();
builder.Services.ConfigureNSwag();
builder.Services.ConfigureCors();
builder.Services.AddControllers();
builder.Services.ConfigureDbContext(configuration);
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("IgnoreSslClient")
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        return new HttpClientHandler
        {
            // Ignore SSL certificate errors (for dev only!)
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
    });


var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
