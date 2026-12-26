using RagDemo.Api.Models;

namespace RagDemo.Api.Services;

public interface IRagService
{
    Task<IngestResponse> IngestAsync(string text, CancellationToken ct);
    Task<AskResponse> AskAsync(string question, CancellationToken ct);
}
