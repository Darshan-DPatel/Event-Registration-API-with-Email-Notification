namespace Event_Registration_API.Models;

public class Registration
{
    public int Id { get; set; }
    public int EventId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegisteredAt { get; set; }

    public Event Event { get; set; } = null!;
}
