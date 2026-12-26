using RagDemo.Api.Models;

namespace RagDemo.Api.Services;

public interface IVectorStore
{
    int Count { get; }
    void Add(Chunk chunk);
    IReadOnlyList<Chunk> Search(float[] query, int top);
}
