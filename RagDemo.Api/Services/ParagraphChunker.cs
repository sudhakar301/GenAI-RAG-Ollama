namespace RagDemo.Api.Services;

public class ParagraphChunker : ITextChunker
{
    public IReadOnlyList<string> Split(string text) =>
        text.ReplaceLineEndings("\n")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}
