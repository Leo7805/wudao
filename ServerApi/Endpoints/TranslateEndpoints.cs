using ServerApi.DTOs;

namespace ServerApi.Endpoints;

public static class TranslateEndpoints
{
    public static IEndpointRouteBuilder MapTranslateEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/translate", (TranslateRequest req) =>
        {
            // Basic validate
            if (string.IsNullOrWhiteSpace(req.Text))
            {
                return Results.BadRequest(new TranslateErrorResponse
                {
                    Success = false,
                    Error = new ErrorDto
                    {
                        Code = "EMPTY_TEXT",
                        Message = "Text is required."
                    }
                });
            }
            
            // Temporarily returns a hardcoded response (will be replaced with OpenAI integration later)
            var response = new TranslateSuccessResponse
            {
                Success = true,
                Data = new TranslateResultDto
                {
                    SourceText = req.Text,
                    ResolvedText = req.Text,
                    Type = "sentence",
                    TranslatedText = "这是一个假的翻译结果",
                    Phonetic = null,
                    Explanations = [],
                    Examples = [],
                    Explanation = "This is a fake explanation.",
                    Provider = "openai"
                }
            };
            return Results.Ok(response);
        });
        return app;
    }
}