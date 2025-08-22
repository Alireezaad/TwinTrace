using ApiOne;
using ApiOne.Interfaces;
using ApiOne.Services;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

ConfigureServices(builder.Services);


static void ConfigureServices(IServiceCollection services)
{
    services.AddHttpClient<IEventSender, EventSender>(con =>
    {
        con.BaseAddress = new Uri("https://localhost:7160/");
        con.DefaultRequestHeaders.Add("Accept", "application/json");
    });
    services.AddLogging(loggingBuilder =>
    {
        loggingBuilder.AddConsole();
    });

    //OpenTelemetry
    services.AddOpenTelemetry()
            .ConfigureResource(resource => resource
                .AddService(serviceName: "DataCollector-API", serviceVersion: "1.0.0"))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddConsoleExporter()
                    .AddOtlpExporter(opt => opt.Endpoint = new Uri("http://localhost:4317"));
            })
            .WithMetrics(metrics =>
            {
                metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddConsoleExporter()
                .AddOtlpExporter(opt => opt.Endpoint = new Uri("http://localhost:4318"));
            });
}

builder.Logging.AddOpenTelemetry(logging =>
{
    logging.IncludeScopes = true;
    logging.IncludeFormattedMessage =  true;
    logging.AddOtlpExporter(opt => opt.Endpoint = new Uri("http://localhost:4319"));
});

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

var eventSender = app.Services.GetRequiredService<EventSender>();

var userEvent = new UserEvent
{
    UserId = "123",
    EventSource = "ApiOne",
    EventType = "UserEvent",
    EventData = "PageView",
    EventTime = DateTime.Now
};
