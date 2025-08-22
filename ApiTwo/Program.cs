using ApiTwo.Interfaces;
using ApiTwo.Services;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

ConfigureServices(builder.Services);


static void ConfigureServices(IServiceCollection services)
{
    services.AddScoped<IEventProcessor, EventProcessor>();
    services.AddLogging(loggingBuilder =>
    {
        loggingBuilder.AddConsole();
    });

    services.AddOpenTelemetry()
        .ConfigureResource(resource => resource
            .AddService(serviceName: "AnalyticsEngine-API", serviceVersion: "1.0.0"))
        .WithTracing(tracing =>
        {
            tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddOtlpExporter(opts => opts.Endpoint = new Uri("http://localhost:4317"));
        })
        .WithMetrics(metrics => 
        {
            metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddConsoleExporter()
            .AddOtlpExporter(opts => opts.Endpoint = new Uri("http://localhost:4318"));
        });
    
    services.AddLogging(loggingBuilder =>
    {
        loggingBuilder.AddOpenTelemetry(options =>
        {
            options.AddOtlpExporter(opts => opts.Endpoint = new Uri("http://localhost:4319"));
        });
    });
}

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
