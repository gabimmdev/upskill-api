using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using UpskillApi.Data;
using UpskillApi.Models;

namespace UpskillApi.Services;

public class IAWorkerService : BackgroundService
{
    private readonly IAQueue _queue;
    private readonly IAIService _ai;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<IAWorkerService> _logger;

    public IAWorkerService(IAQueue queue, IAIService ai, IServiceScopeFactory scopeFactory, ILogger<IAWorkerService> logger)
    {
        _queue = queue;
        _ai = ai;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("IA Worker Service iniciado.");
        
        await foreach (var req in _queue.DequeueAllAsync(stoppingToken))
        {
            try
            {
                _logger.LogInformation("Processando item da fila: Tipo={Type}, Id={Id}", req.EntityType, req.EntityId);

                // Criamos um escopo para que o DbContext seja isolado para este trabalho (Scoped lifetime)
                using var scope = _scopeFactory.CreateScope();
                var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Busque a entidade para análise
                if (req.EntityType == "Job")
                {
                    var job = await ctx.Jobs.Include(j => j.RequiredSkills).FirstOrDefaultAsync(j => j.Id == req.EntityId, stoppingToken);
                    if (job is not null)
                    {
                        var skills = string.Join(", ", job.RequiredSkills.Select(s => s.Name));
                        var prompt = $"Analise a vaga '{job.Title}' da empresa {job.Company} com skills: {skills}. Sugira roadmap de aprendizado e correspondência de perfil genérica.";
                        
                        var res = await _ai.AnalyzeAsync(prompt);
                        
                        _logger.LogInformation("Análise IA para Vaga {JobId} completa. Resultado: {Result}", job.Id, res);
                        // TODO: Salvar 'res' em uma tabela AnalysisResult no DB
                    }
                }
                else if (req.EntityType == "User")
                {
                     var user = await ctx.Users.Include(u => u.Skills).FirstOrDefaultAsync(u => u.Id == req.EntityId, stoppingToken);
                     if (user is not null)
                     {
                         var skills = string.Join(", ", user.Skills.Select(s => s.Name));
                         var prompt = $"Analise o perfil do usuário {user.Name} com as skills: {skills}. Sugira trilhas de requalificação relevantes para o mercado atual.";
                         var res = await _ai.AnalyzeAsync(prompt);
                         _logger.LogInformation("Análise IA para Usuário {UserId} completa. Resultado: {Result}", user.Id, res);
                         // TODO: Salvar 'res' no DB
                     }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar item na fila de IA.");
            }
        }
    }
}