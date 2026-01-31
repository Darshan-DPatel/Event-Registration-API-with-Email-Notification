namespace Event_Registration_API.Services;

/// <summary>
/// Logs email content to the console instead of sending real emails.
/// Used when SendGrid/Mailtrap are not configured.
/// </summary>
public class ConsoleEmailService : IEmailService
{
    private readonly ILogger<ConsoleEmailService> _logger;

    public ConsoleEmailService(ILogger<ConsoleEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendRegistrationConfirmationAsync(
        string toEmail,
        string recipientName,
        string eventName,
        DateTime eventDate,
        string location,
        int registrationId,
        CancellationToken cancellationToken = default)
    {
        var subject = $"Event Registration Confirmation - {eventName}";
        var body = $"""
            Hello {recipientName},

            You have successfully registered for the following event.

            Event Name: {eventName}
            Date: {eventDate:yyyy-MM-dd HH:mm}
            Location: {location}
            Registration ID: {registrationId}

            Thank you for registering.
            """;

        // Log structured data for diagnostics
        _logger.LogInformation(
            "ConsoleEmailService: Registration confirmation (simulated) for {Email}, RegistrationId {RegistrationId}",
            toEmail, registrationId);

        // Write full email content to console as required
        Console.WriteLine("---------- Email (ConsoleEmailService) ----------");
        Console.WriteLine($"To: {toEmail}");
        Console.WriteLine($"Subject: {subject}");
        Console.WriteLine("Body:");
        Console.WriteLine(body);
        Console.WriteLine("--------------------------------------------------");

        return Task.CompletedTask;
    }
}
