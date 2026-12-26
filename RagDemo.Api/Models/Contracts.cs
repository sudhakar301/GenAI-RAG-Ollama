using System.ComponentModel.DataAnnotations;

namespace RagDemo.Api.Models;

public record IngestRequest([Required] string Text);
public record IngestResponse(int Added, int Total);
public record AskRequest([Required] string Question);
public record AskResponse(string Answer, IReadOnlyList<string> Sources);
