using System;
using System.Collections.Generic;
using System.Linq;
using MinhaCarteira.Definicao.Entidade;
using MinhaCarteira.Definicao.Modelo;

namespace MinhaCarteira.Servico.Helper;

/// <summary>
/// Calcula, em tempo real (sem persistência), a gamificação e os avisos do módulo Sonhos/Planos
/// a partir das metas e dos aportes existentes.
/// </summary>
public static class GamificacaoSonhoHelper
{
    public static SonhoGamificacao Calcular(
        IList<Sonho> sonhos,
        IList<AporteSonho> aportes,
        DateTime? hoje = null)
    {
        var data = hoje ?? DateTime.Today;
        sonhos ??= [];
        aportes ??= [];

        var totalAportes = aportes.Count;
        var totalAportado = aportes.Sum(s => s.Valor);
        var maiorAporte = aportes.Count > 0 ? aportes.Max(s => s.Valor) : 0m;
        var metasConcluidas = sonhos.Count(Concluido);
        var metasAtivas = sonhos.Count(s => !Concluido(s));
        var streak = CalcularStreak(aportes, data);
        var aportouNoMes = aportes.Any(a => a.Data.Year == data.Year && a.Data.Month == data.Month);

        return new SonhoGamificacao
        {
            StreakMeses = streak,
            TotalAportes = totalAportes,
            TotalAportado = totalAportado,
            MetasConcluidas = metasConcluidas,
            MetasAtivas = metasAtivas,
            Conquistas = MontarConquistas(totalAportes, streak, metasConcluidas, metasAtivas, maiorAporte, totalAportado),
            Avisos = MontarAvisos(sonhos, aportes, data, streak, metasAtivas, aportouNoMes)
        };
    }

    private static bool Concluido(Sonho sonho) =>
        sonho != null && sonho.ValorAlvo > 0 && sonho.ValorAportado >= sonho.ValorAlvo;

    /// <summary>
    /// Sequência (streak) de meses consecutivos com pelo menos um aporte, contando a partir do
    /// mês atual (ou do mês anterior). Se o último aporte for mais antigo que isso, a sequência é 0.
    /// </summary>
    public static int CalcularStreak(IList<AporteSonho> aportes, DateTime hoje)
    {
        if (aportes == null || aportes.Count == 0)
            return 0;

        var meses = aportes
            .Select(a => a.Data.Year * 12 + a.Data.Month)
            .Distinct()
            .OrderByDescending(o => o)
            .ToList();

        var mesAtual = hoje.Year * 12 + hoje.Month;
        var esperado = meses[0] == mesAtual || meses[0] == mesAtual - 1
            ? meses[0]
            : -1;

        if (esperado < 0)
            return 0;

        var streak = 0;
        foreach (var mes in meses)
        {
            if (mes != esperado)
                break;

            streak++;
            esperado--;
        }

        return streak;
    }

    private static IList<ConquistaSonho> MontarConquistas(
        int totalAportes,
        int streak,
        int metasConcluidas,
        int metasAtivas,
        decimal maiorAporte,
        decimal totalAportado)
    {
        return
        [
            Criar("primeiro-aporte", "Primeiro passo", "Registre seu primeiro aporte no cofrinho.", "fa-seedling",
                totalAportes >= 1, Percentual(totalAportes, 1)),
            Criar("cofrinho-firme", "Cofrinho firme", "Poupe por 3 meses seguidos.", "fa-fire",
                streak >= 3, Percentual(streak, 3)),
            Criar("disciplina", "Disciplina de mestre", "Poupe por 6 meses seguidos.", "fa-medal",
                streak >= 6, Percentual(streak, 6)),
            Criar("meta-concluida", "Sonho realizado", "Conclua uma meta (100%).", "fa-trophy",
                metasConcluidas >= 1, Percentual(metasConcluidas, 1)),
            Criar("colecionador", "Colecionador de sonhos", "Tenha 3 metas em andamento.", "fa-bullseye",
                metasAtivas >= 3, Percentual(metasAtivas, 3)),
            Criar("aporte-significativo", "Aporte de peso", "Faça um aporte único de R$ 1.000 ou mais.", "fa-sack-dollar",
                maiorAporte >= 1000m, Percentual(maiorAporte, 1000m)),
            Criar("poupador-dedicado", "Poupador dedicado", "Acumule R$ 10.000 aportados.", "fa-piggy-bank",
                totalAportado >= 10000m, Percentual(totalAportado, 10000m))
        ];
    }

    private static ConquistaSonho Criar(
        string codigo,
        string titulo,
        string descricao,
        string icone,
        bool desbloqueada,
        int progresso)
    {
        return new ConquistaSonho
        {
            Codigo = codigo,
            Titulo = titulo,
            Descricao = descricao,
            Icone = icone,
            Desbloqueada = desbloqueada,
            Progresso = desbloqueada ? 100 : Math.Clamp(progresso, 0, 100)
        };
    }

    private static int Percentual(decimal atual, decimal meta) =>
        meta <= 0 ? 0 : (int)Math.Round(Math.Min(100m, atual / meta * 100m));

    private static IList<AvisoSonho> MontarAvisos(
        IList<Sonho> sonhos,
        IList<AporteSonho> aportes,
        DateTime hoje,
        int streak,
        int metasAtivas,
        bool aportouNoMes)
    {
        var avisos = new List<AvisoSonho>();

        if (sonhos.Count == 0)
        {
            avisos.Add(new AvisoSonho
            {
                Tipo = "info",
                Icone = "fa-bullseye",
                Titulo = "Crie sua primeira meta",
                Mensagem = "Defina um objetivo e comece a guardar no cofrinho."
            });

            return avisos;
        }

        foreach (var meta in sonhos.Where(Concluido).Take(2))
        {
            avisos.Add(new AvisoSonho
            {
                Tipo = "sucesso",
                Icone = "fa-trophy",
                Titulo = "Meta concluída!",
                Mensagem = $"Parabéns! Você atingiu o objetivo de \"{meta.Nome}\".",
                SonhoId = meta.Id
            });
        }

        if (aportes.Count > 0 && streak == 0)
        {
            avisos.Add(new AvisoSonho
            {
                Tipo = "alerta",
                Icone = "fa-triangle-exclamation",
                Titulo = "Sua sequência foi interrompida",
                Mensagem = "Faz mais de um mês desde o último aporte. Retome suas metas!"
            });
        }
        else if (metasAtivas > 0 && !aportouNoMes && aportes.Count > 0)
        {
            avisos.Add(new AvisoSonho
            {
                Tipo = "info",
                Icone = "fa-circle-info",
                Titulo = "Você ainda não aportou este mês",
                Mensagem = "Registre um aporte para manter sua sequência de poupança."
            });
        }

        foreach (var meta in sonhos.Where(s => s.Prazo.HasValue && !Concluido(s)))
        {
            var dias = (meta.Prazo.Value.Date - hoje.Date).Days;

            if (dias < 0)
            {
                avisos.Add(new AvisoSonho
                {
                    Tipo = "alerta",
                    Icone = "fa-calendar-xmark",
                    Titulo = "Prazo vencido",
                    Mensagem = $"A meta \"{meta.Nome}\" venceu em {meta.Prazo.Value:dd/MM/yyyy}.",
                    SonhoId = meta.Id
                });
            }
            else if (dias <= 30)
            {
                avisos.Add(new AvisoSonho
                {
                    Tipo = "info",
                    Icone = "fa-calendar-day",
                    Titulo = "Prazo se aproximando",
                    Mensagem = $"Faltam {dias} dia(s) para o prazo de \"{meta.Nome}\".",
                    SonhoId = meta.Id
                });
            }
        }

        foreach (var meta in sonhos.Where(s => s.ValorAlvo > 0))
        {
            var pct = meta.ValorAportado / meta.ValorAlvo * 100m;

            if (pct >= 75m && pct < 100m)
            {
                avisos.Add(new AvisoSonho
                {
                    Tipo = "info",
                    Icone = "fa-flag-checkered",
                    Titulo = "Quase lá!",
                    Mensagem = $"\"{meta.Nome}\" está a {(int)Math.Round(pct)}% do objetivo.",
                    SonhoId = meta.Id
                });
            }
        }

        return avisos.Take(6).ToList();
    }
}
