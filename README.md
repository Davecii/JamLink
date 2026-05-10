# JamLink

JamLink is a .NET MAUI starter application for a university assignment. It models a music session platform where students and musicians can create, discover and join jam sessions, studio sessions and songwriting sessions.

The first MVP uses clean MVVM, dependency injection and in-memory services. The structure is intentionally prepared for a later database-backed implementation with EF Core and SQL Server.

## What Is Included

- Demo registration and login using in-memory users.
- Event discovery, event details and participation applications.
- Event creation with validation for event time and venue availability.
- Mock AI text generation for descriptions and title suggestions.
- My Events and Admin Dashboard pages for assignment demonstration.
- xUnit tests for duplicate applications, overlapping bookings, invalid event times and participant limits.

## Demo Accounts

All demo accounts use `Password123!`.

- `leo@jamlink.local` - student
- `maya@jamlink.local` - organizer
- `admin@jamlink.local` - admin

## Run In VS Code

1. Open the `JamLink` folder.
2. Run `dotnet restore JamLink.sln`.
3. Build the test project with `dotnet build tests/JamLink.Tests/JamLink.Tests.csproj`.
4. Run tests with `dotnet test tests/JamLink.Tests/JamLink.Tests.csproj`.
5. Use the .NET MAUI extension or a platform command such as:

```bash
dotnet build src/JamLink.Maui/JamLink.Maui.csproj -f net10.0-maccatalyst
```

The app currently uses in-memory data, so all changes reset when the app restarts.

## Project Layout

```text
src/JamLink.Maui/
  Dtos/
  Models/
  Services/
  ViewModels/
  Views/
tests/JamLink.Tests/
docs/
```

## GitHub

This repository is ready for a GitHub remote. Add your own remote URL and push:

```bash
git remote add origin https://github.com/YOUR-USERNAME/JamLink.git
git push -u origin main
```
