using Microsoft.AspNetCore.Mvc;
using RagDemo.Api.Models;
using RagDemo.Api.Services;

namespace RagDemo.Api.Controllers;

[ApiController]
[Route("api/chat")]
public class ChatController(IRagService rag) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AskResponse>> Ask(AskRequest request, CancellationToken ct)
        => Ok(await rag.AskAsync(request.Question, ct));
}
