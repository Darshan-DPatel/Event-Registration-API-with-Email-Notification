using Event_Registration_API.Data;
using Event_Registration_API.DTOs;
using Event_Registration_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Event_Registration_API.Services;

public class RegistrationService : IRegistrationService
{
    private readonly ApplicationDbContext _db;
    private readonly IEmailService _emailService;

    public RegistrationService(ApplicationDbContext db, IEmailService emailService)
    {
        _db = db;
        _emailService = emailService;
    }

    public async Task<RegistrationResult> RegisterAsync(int eventId, RegisterForEventRequest request, CancellationToken cancellationToken = default)
    {
        var evt = await _db.Events
            .Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.Id == eventId, cancellationToken);

        if (evt is null)
            return new RegistrationResult(false, null, null, RegistrationFailureReason.EventNotFound);

        // Business rule 3: Registration for past events is not allowed
        var now = DateTime.UtcNow;
        if (evt.Date < now)
            return new RegistrationResult(false, null, null, RegistrationFailureReason.PastEvent);

        // Business rule 1: Event capacity cannot be exceeded
        if (evt.Registrations.Count >= evt.Capacity)
            return new RegistrationResult(false, null, null, RegistrationFailureReason.CapacityExceeded);

        // Business rule 2: Same email cannot register twice for the same event
        var duplicate = evt.Registrations.Any(r =>
            string.Equals(r.Email, request.Email, StringComparison.OrdinalIgnoreCase));
        if (duplicate)
            return new RegistrationResult(false, null, null, RegistrationFailureReason.DuplicateEmail);

        var registration = new Registration
        {
            EventId = eventId,
            Name = request.Name,
            Email = request.Email,
            RegisteredAt = now
        };
        _db.Registrations.Add(registration);
        await _db.SaveChangesAsync(cancellationToken);

        // Build confirmation email content (same as what we send)
        var subject = $"Event Registration Confirmation - {evt.Title}";
        var message = $"""
            Hello {request.Name},

            You have successfully registered for the following event.

            Event Name: {evt.Title}
            Date: {evt.Date:yyyy-MM-dd HH:mm}
            Location: {evt.Location}
            Registration ID: {registration.Id}

            Thank you for registering.
            """;

        var confirmationEmail = new ConfirmationEmailDto(
            SentTo: request.Email,
            Subject: subject,
            EventName: evt.Title,
            EventDate: evt.Date,
            Location: evt.Location,
            RegistrationId: registration.Id,
            Message: message
        );

        // Email notification on successful registration
        await _emailService.SendRegistrationConfirmationAsync(
            request.Email,
            request.Name,
            evt.Title,
            evt.Date,
            evt.Location,
            registration.Id,
            cancellationToken);

        return new RegistrationResult(true, ToDto(registration), confirmationEmail, null);
    }

    public async Task<IReadOnlyList<RegistrationDto>> GetByEventIdAsync(int eventId, CancellationToken cancellationToken = default)
    {
        var list = await _db.Registrations
            .Where(r => r.EventId == eventId)
            .OrderBy(r => r.RegisteredAt)
            .ToListAsync(cancellationToken);
        return list.Select(ToDto).ToList();
    }

    public async Task<bool> CancelAsync(int registrationId, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Registrations.FindAsync(new object[] { registrationId }, cancellationToken);
        if (entity is null)
            return false;

        _db.Registrations.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static RegistrationDto ToDto(Registration r) => new(
        r.Id,
        r.EventId,
        r.Name,
        r.Email,
        r.RegisteredAt
    );
}
