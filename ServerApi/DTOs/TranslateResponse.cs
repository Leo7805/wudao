namespace ServerApi.DTOs;

/// <summary>
/// Represents the result of a translation operation.
/// Contains both dictionary-style data (phonetics, explanations, examples)
/// and AI‑generated interpretation for sentences or phrases.
/// </summary>
public sealed class TranslateResultDto
{
    public string SourceText { get; set; } = string.Empty;
    public string? ResolvedText { get; set; }
    public string Type { get; set; } = string.Empty;
    public string TranslatedText { get; set; } = string.Empty;
    
    public string? Phonetic { get; set; }
    public List<string> Explanations { get; set; } = [];
    public List<string> Examples { get; set; } = [];
    public string? Explanation { get; set; }
    
    public string Provider { get; set; } = "openai";
}

public sealed class TranslateSuccessResponse
{
    public bool Success { get; set; } =  true;
    public TranslateResultDto Data { get; set; } = new();
}

public sealed class ErrorDto
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public sealed class TranslateErrorResponse
{
    public bool Success { get; set; } = false;
    public ErrorDto Error { get; set; } = new();
}