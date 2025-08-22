using ApiOne;
using ApiOne.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class EventController(
    IEventSender eventSender) : ControllerBase
{
    private readonly IEventSender _eventSender = eventSender;

    [HttpPost("SendEvent")]
    public async Task<IActionResult> SendEvent([FromBody] UserEvent userEvent)
    {
        var result = await _eventSender.SendUserEventAsync(userEvent);

        if (result)
        {
            return Ok("User event sent successfully");
        }

        return BadRequest("Failed to send user event");
    }
}