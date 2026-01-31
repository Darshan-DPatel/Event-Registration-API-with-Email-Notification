namespace Event_Registration_API.DTOs;

public record RegistrationDto(
    int Id,
    int EventId,
    string Name,
    string Email,
    DateTime RegisteredAt
);

public record RegisterForEventRequest(
    string Name,
    string Email
);

/// <summary>Confirmation email content sent on successful registration. Included in the response so the client can display it.</summary>
public record ConfirmationEmailDto(
    string SentTo,
    string Subject,
    string EventName,
    DateTime EventDate,
    string Location,
    int RegistrationId,
    string Message
);

/// <summary>Response when registration succeeds: registration details + the confirmation email that was sent.</summary>
public record RegisterSuccessResponse(
    RegistrationDto Registration,
    ConfirmationEmailDto ConfirmationEmail
);
