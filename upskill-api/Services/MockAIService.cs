namespace UpskillApi.Services;

public class MockAIService : IAIService
{
    private readonly ILogger<MockAIService> _logger;
    public MockAIService(ILogger<MockAIService> logger) => _logger = logger;

    public Task<string> AnalyzeAsync(string prompt)
    {
        // Resposta rápida simulada - útil para desenvolvimento sem chave
        var fake = $"[MOCK-IA] Análise gerada para prompt (tamanho {prompt.Length}): Sugestões: Aprender X, Y, Z. Compatibilidade: 65%. Roadmap: 3 meses.";
        _logger.LogInformation("Análise Mock: {Result}", fake);
        return Task.FromResult(fake);
    }
}