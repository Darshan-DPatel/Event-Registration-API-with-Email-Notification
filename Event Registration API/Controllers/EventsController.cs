using Event_Registration_API.DTOs;
using Event_Registration_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Event_Registration_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly IEventService _eventService;

    public EventsController(IEventService eventService)
    {
        _eventService = eventService;
    }

    /// <summary>Create a new event.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EventDto>> Create([FromBody] CreateEventRequest request, CancellationToken cancellationToken)
    {
        var created = await _eventService.CreateAsync(request, cancellationToken);
        if (created is null)
            return BadRequest();
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Get all events.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EventDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EventDto>>> GetAll(CancellationToken cancellationToken)
    {
        var list = await _eventService.GetAllAsync(cancellationToken);
        return Ok(list);
    }

    /// <summary>Get event by ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var evt = await _eventService.GetByIdAsync(id, cancellationToken);
        if (evt is null)
            return NotFound();
        return Ok(evt);
    }

    /// <summary>Delete an event. Fails if the event has any registrations.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _eventService.DeleteAsync(id, cancellationToken);
        return result switch
        {
            DeleteEventResult.Deleted => NoContent(),
            DeleteEventResult.NotFound => NotFound(),
            DeleteEventResult.HasRegistrations => BadRequest("Event cannot be deleted because it has existing registrations."),
            _ => BadRequest()
        };
    }
}
