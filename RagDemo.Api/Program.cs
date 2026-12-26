using Microsoft.Extensions.AI;
using OllamaSharp;
using RagDemo.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var ollama = builder.Configuration.GetSection("Ollama");
var url = new Uri(ollama["Url"]!);

builder.Services.AddSingleton<IChatClient>(new OllamaApiClient(url, ollama["ChatModel"]!));
builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(
    new OllamaApiClient(url, ollama["EmbeddingModel"]!));

//builder.Services.AddSingleton<IVectorStore, InMemoryVectorStore>();
builder.Services.AddSingleton<IVectorStore, SqlVectorStore>();
builder.Services.AddSingleton<ITextChunker, ParagraphChunker>();
builder.Services.AddScoped<IRagService, RagService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
