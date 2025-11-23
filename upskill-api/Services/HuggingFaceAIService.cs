using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace UpskillApi.Services;

public class HuggingFaceAIService : IAIService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly ILogger<HuggingFaceAIService> _logger;
    private const string ApiUrl = "https://api-inference.huggingface.co/models/gpt2"; // Exemplo

    public HuggingFaceAIService(IConfiguration cfg, ILogger<HuggingFaceAIService> logger)
    {
        _apiKey = cfg["HUGGINGFACE_API_KEY"] ?? throw new ArgumentNullException("HUGGINGFACE_API_KEY", "A chave da Hugging Face deve ser configurada.");
        _http = new HttpClient();
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        _logger = logger;
    }

    public async Task<string> AnalyzeAsync(string prompt)
    {
        try
        {
            var payload = new { inputs = prompt };
            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            
            var resp = await _http.PostAsync(ApiUrl, content);
            resp.EnsureSuccessStatusCode();

            var respBody = await resp.Content.ReadAsStringAsync();
            _logger.LogInformation("Análise HuggingFace bem-sucedida para prompt: {Prompt}", prompt);
            return respBody;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Erro ao chamar API da Hugging Face. Verifique a chave e o endpoint.");
            // Falback ou relançar exceção
            return "[HUGGINGFACE-ERRO] Falha na chamada da API: " + ex.Message;
        }
    }
}