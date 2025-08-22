using System.Text;
using System.Text.Json;
using ApiOne.Interfaces;

namespace ApiOne.Services;

public class EventSender(
    HttpClient httpClient,
    ILogger<EventSender> logger) : IEventSender, IDisposable
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ILogger<EventSender> _logger = logger;

    public void Dispose()
    {
        _httpClient.Dispose();
    }

    public async Task<bool> SendUserEventAsync(UserEvent userEvent)
    {
        try
        {
            var jsonData = JsonSerializer.Serialize(userEvent);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            _logger.LogInformation("Sending user event to API Two: {UserEvent}", jsonData);

            var response = await _httpClient.PostAsync("/api/Collector/ReceiveEvents", content);
    
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("User event sent to API Two: {UserEvent}", userEvent);
                return true;
            }

            _logger.LogError("Failed to send user event to API Two: {UserEvent}", userEvent);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending user event to API Two: {UserEvent}", userEvent);
            return false;
        }
    }
}