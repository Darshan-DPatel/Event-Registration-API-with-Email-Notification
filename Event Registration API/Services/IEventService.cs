using Event_Registration_API.DTOs;

namespace Event_Registration_API.Services;

public interface IEventService
{
    Task<EventDto?> CreateAsync(CreateEventRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EventDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EventDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<DeleteEventResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public enum DeleteEventResult
{
    Deleted,
    NotFound,
    HasRegistrations
}
