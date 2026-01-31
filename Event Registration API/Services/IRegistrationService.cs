using Event_Registration_API.DTOs;

namespace Event_Registration_API.Services;

public interface IRegistrationService
{
    Task<RegistrationResult> RegisterAsync(int eventId, RegisterForEventRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegistrationDto>> GetByEventIdAsync(int eventId, CancellationToken cancellationToken = default);
    Task<bool> CancelAsync(int registrationId, CancellationToken cancellationToken = default);
}

public enum RegistrationFailureReason
{
    EventNotFound,
    PastEvent,
    CapacityExceeded,
    DuplicateEmail
}

public record RegistrationResult(bool Success, RegistrationDto? Registration, ConfirmationEmailDto? ConfirmationEmail, RegistrationFailureReason? FailureReason);
