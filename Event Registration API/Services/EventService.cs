using Event_Registration_API.Data;
using Event_Registration_API.DTOs;
using Event_Registration_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Event_Registration_API.Services;

public class EventService : IEventService
{
    private readonly ApplicationDbContext _db;

    public EventService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<EventDto?> CreateAsync(CreateEventRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new Event
        {
            Title = request.Title,
            Description = request.Description,
            Date = request.Date,
            Capacity = request.Capacity,
            Location = request.Location
        };
        _db.Events.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return ToDto(entity);
    }

    public async Task<IReadOnlyList<EventDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var list = await _db.Events.OrderBy(e => e.Date).ToListAsync(cancellationToken);
        return list.Select(ToDto).ToList();
    }

    public async Task<EventDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Events.FindAsync(new object[] { id }, cancellationToken);
        return entity is null ? null : ToDto(entity);
    }

    /// <summary>
    /// Deletes an event. Fails if any registrations exist (business rule 4).
    /// </summary>
    public async Task<DeleteEventResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Events
            .Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (entity is null)
            return DeleteEventResult.NotFound;

        if (entity.Registrations.Count > 0)
            return DeleteEventResult.HasRegistrations;

        _db.Events.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return DeleteEventResult.Deleted;
    }

    private static EventDto ToDto(Event e) => new(
        e.Id,
        e.Title,
        e.Description,
        e.Date,
        e.Capacity,
        e.Location
    );
}
