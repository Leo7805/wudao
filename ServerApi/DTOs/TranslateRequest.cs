namespace ServerApi.DTOs;

/// <summary>
/// Represents the payload for a translation request.
/// </summary>
public sealed class TranslateRequest
{
    /// <summary>
    /// The raw text the user wants to translate.
    /// </summary>
    public string Text { get; set; } = string.Empty;
}