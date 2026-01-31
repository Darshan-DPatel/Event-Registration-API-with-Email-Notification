# Event Registration API

A small Web API for event registration with optional email confirmation (Console, SendGrid, or Mailtrap).

## Requirements

- .NET 8 SDK

## Setup

1. **Restore and build**
   ```bash
   dotnet restore
   dotnet build
   ```

2. **Database**
   - SQLite is used by default. The database file `events.db` is created in the project directory on first run.
   - Migrations are applied automatically when the application starts.
   - To create a migration manually: `dotnet ef migrations add <MigrationName> --project "Event Registration API"`

3. **Run the API**
   ```bash
   dotnet run
   ```
   - API: https://localhost:7xxx (see launchSettings.json for port)
   - Swagger UI: https://localhost:7xxx/swagger

## Email Configuration

By default, the **ConsoleEmailService** is used: confirmation emails are logged to the console only (no external setup).

### Optional: SendGrid

1. Sign up at [SendGrid](https://sendgrid.com/) and create an API key.
2. In `appsettings.json` or User Secrets, set:
   ```json
   "Email": {
     "Provider": "SendGrid",
     "SendGridApiKey": "YOUR_SENDGRID_API_KEY"
   }
   ```
3. Register a SendGrid implementation of `IEmailService` in `Program.cs` (e.g. when `Provider == "SendGrid"`).

### Optional: Mailtrap

1. Sign up at [Mailtrap](https://mailtrap.io/) and get an API token.
2. In `appsettings.json` or User Secrets, set:
   ```json
   "Email": {
     "Provider": "Mailtrap",
     "MailtrapApiToken": "YOUR_MAILTRAP_API_TOKEN"
   }
   ```
3. Register a Mailtrap implementation of `IEmailService` in `Program.cs` when `Provider == "Mailtrap"`.

**Note:** Do not commit API keys. Use User Secrets (`dotnet user-secrets set "Email:SendGridApiKey" "your-key"`) or environment variables in production.

## API Overview (Swagger)

| Area | Method | Endpoint | Description |
|------|--------|----------|-------------|
| Events | POST | /api/events | Create event |
| Events | GET | /api/events | Get all events |
| Events | GET | /api/events/{id} | Get event by ID |
| Events | DELETE | /api/events/{id} | Delete event (fails if registrations exist) |
| Registrations | POST | /api/registrations/events/{eventId} | Register for event (sends confirmation email) |
| Registrations | GET | /api/registrations/events/{eventId} | Get registrations for event |
| Registrations | DELETE | /api/registrations/{registrationId} | Cancel registration |

## Business Rules

1. Event capacity cannot be exceeded.
2. The same email cannot register twice for the same event.
3. Registration for past events is not allowed.
4. An event cannot be deleted if it has any registrations.

## Confirmation Email (on successful registration)

- Event name, date, location, and registration ID are included (ConsoleEmailService logs these to the console).
