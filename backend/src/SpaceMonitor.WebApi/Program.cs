using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Serilog;
using SpaceMonitor.Application;
using SpaceMonitor.Infrastructure;
using SpaceMonitor.Infrastructure.Persistence;
using SpaceMonitor.Infrastructure.SignalR;
using SpaceMonitor.WebApi.Configuration;
using SpaceMonitor.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Configurar Forwarded Headers para funcionar atras de proxy reverso (ngrok, nginx, etc)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddControllers();
builder.Services.AddSwaggerConfiguration();
builder.Services.AddCorsConfiguration(builder.Configuration);
builder.Services.AddRateLimitingConfiguration(builder.Configuration);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Aplicar migrations automaticamente na inicialização
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SpaceMonitorDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        logger.LogInformation("Applying database migrations...");
        dbContext.Database.Migrate();
        logger.LogInformation("Database migrations applied successfully");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while applying database migrations");
        throw;
    }
}

// Forwarded Headers deve ser o primeiro middleware para funcionar com ngrok/proxy
app.UseForwardedHeaders();

// CORS deve vir antes de outros middlewares para permitir preflight requests (OPTIONS)
app.UseCors(CorsConfiguration.PolicyName);

// Middlewares de segurança (ordem importa!)
app.UseMiddleware<SecurityHeadersMiddleware>();      // Headers de segurança em todas as respostas
app.UseMiddleware<RequestValidationMiddleware>();    // Bloqueia requests maliciosas
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger habilitado em todos os ambientes pois a API é pública
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Space Weather Monitor API v1");
    c.RoutePrefix = string.Empty;
    c.DocumentTitle = "Space Weather Monitor API";
});

// Não usar HttpsRedirection quando atrás de proxy (ngrok já faz HTTPS)
if (!app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<IssPositionHub>("/hubs/iss");

app.Run();
