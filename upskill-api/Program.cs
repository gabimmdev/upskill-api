using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UpskillApi.Data;
using UpskillApi.Services;
using UpskillApi.Repositories;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// Configuração
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Banco de Dados: SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=upskill.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Caching
builder.Services.AddMemoryCache();

// Fila IA + Hosted Service
builder.Services.AddSingleton<IAQueue>();
builder.Services.AddHostedService<IAWorkerService>();

// Implementação de IA: Mock (padrão) ou Hugging Face
if (!string.IsNullOrEmpty(builder.Configuration["HUGGINGFACE_API_KEY"]))
{
    builder.Services.AddSingleton<IAIService, HuggingFaceAIService>();
    Console.WriteLine("Usando HuggingFaceAIService.");
}
else
{
    builder.Services.AddSingleton<IAIService, MockAIService>();
    Console.WriteLine("Usando MockAIService. Defina HUGGINGFACE_API_KEY para usar Hugging Face.");
}

// Repositório Genérico
builder.Services.AddScoped(typeof(GenericRepository<>));

var app = builder.Build();

// Aplicação
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health", () => Results.Ok("OK"));

app.Run();