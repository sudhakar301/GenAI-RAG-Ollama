namespace RagDemo.Api.Services;

public interface ITextChunker
{
    IReadOnlyList<string> Split(string text);
}
