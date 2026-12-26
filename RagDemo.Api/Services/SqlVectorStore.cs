using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using RagDemo.Api.Models;

namespace RagDemo.Api.Services;

public class SqlVectorStore(IConfiguration config) : IVectorStore
{
    private readonly string _connectionString = config.GetConnectionString("Default")!;

    public async Task<int> CountAsync(CancellationToken ct)
    {
        await using var con = await OpenAsync(ct);
        await using var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Chunks", con);
        return (int)(await cmd.ExecuteScalarAsync(ct))!;
    }

    public async Task AddAsync(Chunk chunk, CancellationToken ct)
    {
        await using var con = await OpenAsync(ct);
        await using var cmd = new SqlCommand(
            "INSERT INTO dbo.Chunks (Content, Embedding) VALUES (@content, @vector)", con);
        cmd.Parameters.Add("@content", SqlDbType.NVarChar, -1).Value = chunk.Text;
        cmd.Parameters.Add("@vector", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(chunk.Vector);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task<IReadOnlyList<string>> SearchAsync(float[] query, int top, CancellationToken ct)
    {
        await using var con = await OpenAsync(ct);
        await using var cmd = new SqlCommand("SELECT Content, Embedding FROM dbo.Chunks", con);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        var scored = new List<(string Text, double Score)>();
        while (await reader.ReadAsync(ct))
        {
            var vector = JsonSerializer.Deserialize<float[]>(reader.GetString(1))!;
            scored.Add((reader.GetString(0), Cosine(query, vector)));
        }

        return scored.OrderByDescending(x => x.Score)
                     .Take(top)
                     .Select(x => x.Text)
                     .ToList();
    }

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

    private async Task<SqlConnection> OpenAsync(CancellationToken ct)
    {
        var con = new SqlConnection(_connectionString);
        await con.OpenAsync(ct);
        return con;
    }
}