using Microsoft.Extensions.AI;
using RagDemo.Api.Models;

namespace RagDemo.Api.Services;

public class RagService(
    IChatClient chat,
    IEmbeddingGenerator<string, Embedding<float>> embedder,
    IVectorStore store,
    ITextChunker chunker) : IRagService
{
    public async Task<IngestResponse> IngestAsync(string text, CancellationToken ct)
    {
        var parts = chunker.Split(text);
        foreach (var part in parts)
        {
            var vector = await embedder.GenerateVectorAsync("search_document: " + part, cancellationToken: ct);
            await store.AddAsync(new Chunk(part, vector.ToArray()), ct);
        }
        return new IngestResponse(parts.Count, await store.CountAsync(ct));
    }

    public async Task<AskResponse> AskAsync(string question, CancellationToken ct)
    {
        if (await store.CountAsync(ct) == 0)
            return new AskResponse("No documents yet. Add some first.", []);

        var query = await embedder.GenerateVectorAsync("search_query: " + question, cancellationToken: ct);
        var sources = await store.SearchAsync(query.ToArray(), 3, ct);

        var prompt = $"""
            Answer using only the context below.
            If the answer is not there, say you don't know.

            Context:
            {string.Join("\n---\n", sources)}

            Question: {question}
            """;

        var response = await chat.GetResponseAsync(prompt, cancellationToken: ct);
        return new AskResponse(response.Text, sources);
    }
}
