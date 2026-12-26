using RagDemo.Api.Models;

namespace RagDemo.Api.Services;

public interface IVectorStore
{
    Task<int> CountAsync(CancellationToken ct);
    Task AddAsync(Chunk chunk, CancellationToken ct);
    Task<IReadOnlyList<string>> SearchAsync(float[] query, int top, CancellationToken ct);

}
