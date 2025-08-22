namespace ApiTwo.Interfaces;

public interface IEventProcessor
{
    Task<ProcessedEvent> ProcessEventAsync(UserEvent userEvent);
}