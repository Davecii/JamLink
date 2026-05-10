# JamLink Architecture

JamLink follows a layered MVVM structure:

- `Views/` contains XAML pages and minimal code-behind.
- `ViewModels/` contains presentation state and commands.
- `Services/` contains application logic and in-memory persistence.
- `Models/` contains domain entities.
- `Dtos/` contains request and response objects used by the UI and services.

The current data store is `InMemoryJamLinkDataStore`. It is registered as a singleton so app data survives while the app is running. Service interfaces are used throughout so persistence can later move to EF Core without rewriting the UI.

## Layers

`Models/` contains domain entities such as `Event`, `Venue`, `User`, `SessionType` and `Participation`. Enums live under `Models/Enums`.

`Dtos/` contains request and response records. View models depend on DTOs rather than exposing domain entities directly.

`Services/` contains interfaces plus in-memory implementations:

- `AuthService` handles demo registration and login.
- `EventService` handles event queries, creation and venue booking checks.
- `ParticipationService` handles applications and approval rules.
- `MockAiTextService` provides deterministic AI-like suggestions without external services.
- `UserContextService` stores the signed-in user for the current app session.

`ViewModels/` contains observable state and commands. Each view model inherits from `BaseViewModel` for property change notification, busy state and error handling.

`Views/` contains XAML pages with minimal code-behind. Pages resolve their view models from the MAUI service provider and keep navigation logic in commands where practical.

## Business Rules

- A user cannot apply to the same event more than once.
- A venue cannot be double-booked for overlapping events.
- Approved participants must not exceed `MaxParticipants`.
- Event start time must be before event end time.

## Future Persistence

The service interfaces are the main boundary for future persistence. A later version can add a `JamLink.Infrastructure` project with EF Core repositories and register those implementations in `MauiProgram.cs`.
