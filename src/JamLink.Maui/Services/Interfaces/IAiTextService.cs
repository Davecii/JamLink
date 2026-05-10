using JamLink.Maui.Dtos;

namespace JamLink.Maui.Services.Interfaces;

public interface IAiTextService
{
    Task<string> GenerateDescriptionAsync(EventDraftDto draft);
    Task<IReadOnlyList<string>> SuggestTitlesAsync(EventDraftDto draft);
}
