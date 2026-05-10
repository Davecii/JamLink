# JamLink Architecture

JamLink follows a layered MVVM structure:

- `Views/` contains XAML pages and minimal code-behind.
- `ViewModels/` contains presentation state and commands.
- `Services/` contains application logic and in-memory persistence.
- `Models/` contains domain entities.
- `Dtos/` contains request and response objects used by the UI and services.

The current data store is `InMemoryJamLinkDataStore`. It is registered as a singleton so app data survives while the app is running. Service interfaces are used throughout so persistence can later move to EF Core without rewriting the UI.

