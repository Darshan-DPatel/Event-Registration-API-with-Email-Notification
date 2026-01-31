using Event_Registration_API.DTOs;
using Event_Registration_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Event_Registration_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    /// <summary>Register for an event. Sends confirmation email on success and returns registration plus the email content in the response.</summary>
    [HttpPost("events/{eventId:int}")]
    [ProducesResponseType(typeof(RegisterSuccessResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegisterSuccessResponse>> Register(
        int eventId,
        [FromBody] RegisterForEventRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _registrationService.RegisterAsync(eventId, request, cancellationToken);

        if (!result.Success)
        {
            return result.FailureReason switch
            {
                RegistrationFailureReason.EventNotFound => NotFound("Event not found."),
                RegistrationFailureReason.PastEvent => BadRequest("Registration for past events is not allowed."),
                RegistrationFailureReason.CapacityExceeded => BadRequest("Event capacity has been reached."),
                RegistrationFailureReason.DuplicateEmail => BadRequest("This email is already registered for this event."),
                _ => BadRequest("Registration failed.")
            };
        }

        var response = new RegisterSuccessResponse(result.Registration!, result.ConfirmationEmail!);
        return CreatedAtAction(
            nameof(GetByEventId),
            new { eventId },
            response);
    }

    /// <summary>Get all registrations for an event.</summary>
    [HttpGet("events/{eventId:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<RegistrationDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RegistrationDto>>> GetByEventId(int eventId, CancellationToken cancellationToken)
    {
        var list = await _registrationService.GetByEventIdAsync(eventId, cancellationToken);
        return Ok(list);
    }

    /// <summary>Cancel a registration by registration ID.</summary>
    [HttpDelete("{registrationId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Cancel(int registrationId, CancellationToken cancellationToken)
    {
        var cancelled = await _registrationService.CancelAsync(registrationId, cancellationToken);
        if (!cancelled)
            return NotFound();
        return NoContent();
    }
}
