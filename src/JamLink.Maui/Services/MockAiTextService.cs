using JamLink.Maui.Dtos;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.Services;

public class MockAiTextService : IAiTextService
{
    public Task<string> GenerateDescriptionAsync(EventDraftDto draft)
    {
        var sessionType = string.IsNullOrWhiteSpace(draft.SessionTypeName) ? "music session" : draft.SessionTypeName;
        var genre = string.IsNullOrWhiteSpace(draft.Genre) ? "open genre" : draft.Genre;
        var venue = string.IsNullOrWhiteSpace(draft.VenueName) ? "campus venue" : draft.VenueName;

        var description = $"Join a focused {sessionType.ToLowerInvariant()} for musicians interested in {genre}. " +
            $"The session takes place at {venue} and is designed for collaboration, feedback and practical playing time. " +
            "Bring your instrument, a few ideas and an open mind.";

        return Task.FromResult(description);
    }

    public Task<IReadOnlyList<string>> SuggestTitlesAsync(EventDraftDto draft)
    {
        var genre = string.IsNullOrWhiteSpace(draft.Genre) ? "Campus" : draft.Genre.Trim();
        var sessionType = string.IsNullOrWhiteSpace(draft.SessionTypeName) ? "Session" : draft.SessionTypeName.Trim();

        IReadOnlyList<string> titles =
        [
            $"{genre} {sessionType}",
            $"{genre} Collaboration Night",
            $"Campus {genre} Lab"
        ];

        return Task.FromResult(titles);
    }
}
