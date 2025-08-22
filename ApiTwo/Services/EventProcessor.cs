using ApiTwo.Interfaces;

namespace ApiTwo.Services;

public class EventProcessor(
    ILogger<EventProcessor> logger) : IEventProcessor
{
    private readonly ILogger<EventProcessor> _logger = logger;

    public async Task<ProcessedEvent> ProcessEventAsync(UserEvent userEvent)
    {
        _logger.LogInformation("Processing user event: {UserEvent}", userEvent);

        return new ProcessedEvent
        {
            UserEvent = userEvent,
            Status = "Processed",
            ProcessedAt = DateTime.Now
        };
    }
}