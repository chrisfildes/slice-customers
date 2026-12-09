using ApiHost.Configuration;
using ApiHost.Telemetry;
using Customers;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Scalar.AspNetCore;
using Sharpwork.Common.Endpoints;
using Sharpwork.Common.Hosting;
using Sharpwork.Common.Identity;
using Sharpwork.Common.IntegrationEvents.Transport;
using Sharpwork.Common.Messaging;
using Sharpwork.Common.RateLimiting;
using Sharpwork.Common.Telemetry;
using Sharpwork.Common.Time;

var builder = WebApplication.CreateBuilder(args);

builder.AddLocalSettings(args);

var services = builder.Services;
var configuration = builder.Configuration;

builder.AddSharpworkTelemetry("slice-customers-host")
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation(options =>
            options.Filter = context => !context.Request.Path.StartsWithSegments("/health"))
        .AddHttpClientInstrumentation()
        .AddSqlClientInstrumentation()
        .AddProcessor(new SqlStatementRedactionProcessor()))
    .WithMetrics(metrics => metrics
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSqlClientInstrumentation()
        .AddMeter("System.Runtime"));

services.AddProblemDetails();
services.AddOpenApi();
services.AddHttpContextAccessor();

services.AddDistributedMemoryCache();

services.AddSingleton<ICurrentDateTimeService, CurrentDateTimeService>();
services.AddScoped<ICurrentUserService, CurrentUserService>();

services.AddJwtAuthentication(configuration, builder.Environment);
services.RequireExplicitAllowedHosts(configuration, builder.Environment);

services.AddApiRateLimiting();
services.AddRequestLimits();

services.AddIntegrationEventBus(configuration);

// Modules: one Add<Module>Module call each, before AddCQRSDecorators
services.AddCustomersModule(configuration);

services.AddCQRSDecorators();

var app = builder.Build();

app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = ex => ex is BadHttpRequestException badRequest
        ? badRequest.StatusCode
        : StatusCodes.Status500InternalServerError
});
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous();
    app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription().AllowAnonymous();
}

app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapHealthEndpoints();
app.MapEndpoints();

await app.RunAsync();

public partial class Program;
