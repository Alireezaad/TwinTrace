namespace ApiOne.Interfaces;

public interface IEventSender
{
    Task<bool> SendUserEventAsync(UserEvent userEvent);
}