# RagDemo - local RAG with ASP.NET Core and Ollama (no API key)

1. Install the .NET 10 SDK and Ollama (https://ollama.com).
2. Run: `ollama pull llama3.2` and `ollama pull nomic-embed-text`
3. Run: `dotnet run --project RagDemo.Api` (or open RagDemo.sln and press F5)
4. Send the requests in `RagDemo.Api/RagDemo.Api.http`.

Data is kept in memory and is lost when the app stops.
