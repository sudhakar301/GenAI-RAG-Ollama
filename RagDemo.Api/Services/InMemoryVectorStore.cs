using System.Collections.Concurrent;
using RagDemo.Api.Models;

namespace RagDemo.Api.Services;

public class InMemoryVectorStore : IVectorStore
{
    private readonly ConcurrentQueue<Chunk> _chunks = new();

    public int Count => _chunks.Count;

    public void Add(Chunk chunk) => _chunks.Enqueue(chunk);

    public IReadOnlyList<Chunk> Search(float[] query, int top) =>
        _chunks.OrderByDescending(c => Cosine(query, c.Vector)).Take(top).ToList();

    private static double Cosine(float[] a, float[] b)
    {
        double dot = 0, magA = 0, magB = 0;
        for (var i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            magA += a[i] * a[i];
            magB += b[i] * b[i];
        }
        return dot / (Math.Sqrt(magA) * Math.Sqrt(magB));
    }
}
