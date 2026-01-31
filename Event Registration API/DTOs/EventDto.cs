namespace Event_Registration_API.DTOs;

public record EventDto(
    int Id,
    string Title,
    string Description,
    DateTime Date,
    int Capacity,
    string Location
);

public record CreateEventRequest(
    string Title,
    string Description,
    DateTime Date,
    int Capacity,
    string Location
);

public record UpdateEventRequest(
    string? Title,
    string? Description,
    DateTime? Date,
    int? Capacity,
    string? Location
);
