using Microsoft.AspNetCore.Mvc;
using RagDemo.Api.Models;
using RagDemo.Api.Services;

namespace RagDemo.Api.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentsController(IRagService rag) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<IngestResponse>> Ingest(IngestRequest request, CancellationToken ct)
        => Ok(await rag.IngestAsync(request.Text, ct));
}
