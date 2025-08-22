using ApiTwo.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiTwo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CollectorController : ControllerBase
{
    private readonly IEventProcessor _eventProcessor;

    public CollectorController(IEventProcessor eventProcessor)
    {
        _eventProcessor = eventProcessor;
    }

    [HttpPost("ReceiveEvents")]
    public  async Task<IActionResult> ReceiveEvent([FromBody] UserEvent userEvent, CancellationToken cancellation)
    {
        var processedEvent = await _eventProcessor.ProcessEventAsync(userEvent);

        return Ok(processedEvent);
    }
}