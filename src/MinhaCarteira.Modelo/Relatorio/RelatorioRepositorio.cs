using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MinhaCarteira.Definicao.Relatorio.EvolucaoCreditos;
using MinhaCarteira.Definicao.Relatorio.EvolucaoGastos;
using MinhaCarteira.Definicao.Relatorio.EvolucaoSaldo;
using MinhaCarteira.Definicao.Relatorio.EvolucaoSaldoPeriodo;
using MinhaCarteira.Definicao.Relatorio.FluxoCaixa;
using MinhaCarteira.Definicao.Relatorio.GastosPorCategoriaPeriodo;
using MinhaCarteira.Definicao.Relatorio.MovimentoBancarioPeriodo;
using MinhaCarteira.Modelo.Data;

namespace MinhaCarteira.Modelo.Relatorio;

public class RelatorioRepositorio(RelatorioContext contexto, MinhaCarteiraContext carteiraContexto)
{
    protected RelatorioContext Contexto { get; } = contexto;
    protected MinhaCarteiraContext CarteiraContexto { get; } = carteiraContexto;

    public async Task<Tuple<FluxoCaixa, int>> FluxoCaixa(int ano, Guid OrganizacaoId)
    {
        var OrganizacaoIdLiteral = OrganizacaoId.ToString();
        var anoLiteral = ano.ToString(System.Globalization.CultureInfo.InvariantCulture);
        
        string cmdConsulta = @$"
SELECT 
  origem, 
  CategoriaPaiNome, 
  CategoriaNome, 
  ""Janeiro"", 
  ""Fevereiro"", 
  ""Março"", 
  ""Abril"", 
  ""Maio"", 
  ""Junho"", 
  ""Julho"", 
  ""Agosto"", 
  ""Setembro"", 
  ""Outubro"", 
  ""Novembro"", 
  ""Dezembro"", 
  ""Total""
FROM 
  crosstab(
    $$ 
    SELECT 
      tmp.""rowid"", 
      tmp.""origem"", 
      tmp.""categoriapainome"", 
      tmp.""categorianome"", 
      tmp.""competencia"", 
      SUM(tmp.""valor"") AS valor 
    From 
      (
        SELECT 
          (
            'Realizado::' || COALESCE(ctgPai.""Nome"", 'Sem Pai') || '::' || ctg.""Nome""
          ) AS rowid, 
          'Realizado' AS origem, 
          COALESCE(ctgPai.""Nome"", 'Sem Pai') AS CategoriaPaiNome, 
          ctg.""Nome""AS CategoriaNome, 
          COALESCE(
            CASE to_char(
              to_date(
                mov.""Competencia""|| '01', 'YYYYMMDD'
              ), 
              'MM'
            ) WHEN '01' THEN 'Janeiro' WHEN '02' THEN 'Fevereiro' WHEN '03' THEN 'Março' WHEN '04' THEN 'Abril' WHEN '05' THEN 'Maio' WHEN '06' THEN 'Junho' WHEN '07' THEN 'Julho' WHEN '08' THEN 'Agosto' WHEN '09' THEN 'Setembro' WHEN '10' THEN 'Outubro' WHEN '11' THEN 'Novembro' WHEN '12' THEN 'Dezembro' END, 
            'Total'
          ) AS competencia, 
          ROUND(
            CASE WHEN mov.""TipoMovimento""= 'Debito' THEN mov.""Valor""* -1 WHEN mov.""TipoMovimento""= 'Credito' THEN mov.""Valor""END, 
            2
          ) AS valor 
        FROM 
         ""MovimentoBancario""mov 
          INNER JOIN""Categoria""ctg ON ctg.""Id""= mov.""CategoriaId""
          LEFT JOIN""Categoria""ctgPai ON ctgPai.""Id""= ctg.""CategoriaPaiId""
        WHERE 
          mov.""Deletado""= FALSE 
          AND mov.""OrganizacaoId""= '{OrganizacaoIdLiteral}' 
          AND SUBSTRING(mov.""Competencia"", 1, 4) = '{anoLiteral}' 
          AND ctg.""IgnorarMovimentacoes""= FALSE 
        UNION ALL 
        SELECT 
          (
            'Realizado::' || COALESCE(ctgPai.""Nome"", 'Sem Pai') || '::' || ctg.""Nome""
          ) AS rowid, 
          'Realizado', 
          COALESCE(ctgPai.""Nome"", 'Sem Pai'), 
          ctg.""Nome"", 
          'Total', 
          ROUND(
            SUM(
              CASE WHEN mov.""TipoMovimento""= 'Debito' THEN mov.""Valor""* -1 WHEN mov.""TipoMovimento""= 'Credito' THEN mov.""Valor""END
            ), 
            2
          ) 
        FROM 
         ""MovimentoBancario""mov 
          INNER JOIN""Categoria""ctg ON ctg.""Id""= mov.""CategoriaId""
          LEFT JOIN""Categoria""ctgPai ON ctgPai.""Id""= ctg.""CategoriaPaiId""
        WHERE 
          mov.""Deletado""= FALSE 
          AND mov.""OrganizacaoId""= '{OrganizacaoIdLiteral}' 
          AND SUBSTRING(mov.""Competencia"", 1, 4) = '{anoLiteral}' 
          AND ctg.""IgnorarMovimentacoes""= FALSE 
        GROUP BY 
          ctgPai.""Nome"", 
          ctg.""Nome""
      ) as tmp 
    group by 
      tmp.""rowid"", 
      tmp.""origem"", 
      tmp.""categoriapainome"", 
      tmp.""categorianome"", 
      tmp.""competencia""
	  
	  $$, 
      $$ VALUES 
      ('Janeiro'), 
      ('Fevereiro'), 
      ('Março'), 
      ('Abril'), 
      ('Maio'), 
      ('Junho'), 
      ('Julho'), 
      ('Agosto'), 
      ('Setembro'), 
      ('Outubro'), 
      ('Novembro'), 
      ('Dezembro'), 
      ('Total') $$
  ) AS realizado(
    rowid text, origem text, CategoriaPaiNome text, 
    CategoriaNome text,""Janeiro""numeric, 
   ""Fevereiro""numeric,""Março""numeric, 
   ""Abril""numeric,""Maio""numeric, 
   ""Junho""numeric,""Julho""numeric, 
   ""Agosto""numeric,""Setembro""numeric, 
   ""Outubro""numeric,""Novembro""numeric, 
   ""Dezembro""numeric,""Total""numeric
  ) 
  
UNION 

SELECT 
  origem, 
  CategoriaPaiNome, 
  CategoriaNome, 
  ""Janeiro"", 
  ""Fevereiro"", 
  ""Março"", 
  ""Abril"", 
  ""Maio"", 
  ""Junho"", 
  ""Julho"", 
  ""Agosto"", 
  ""Setembro"", 
  ""Outubro"", 
  ""Novembro"", 
  ""Dezembro"", 
  ""Total""
FROM 
  crosstab(
    $$ 
    SELECT 
      tmp.""rowid"", 
      tmp.""origem"", 
      tmp.""categoriapainome"", 
      tmp.""categorianome"", 
      tmp.""competencia"", 
      SUM(tmp.""valor"") AS valor 
    From 
      (
        SELECT 
          (
            'Planejado::' || COALESCE(ctgPai.""Nome"", 'Sem Pai') || '::' || ctg.""Nome""
          ) AS rowid, 
          'Planejado' AS origem, 
          COALESCE(ctgPai.""Nome"", 'Sem Pai') AS CategoriaPaiNome, 
          ctg.""Nome""AS CategoriaNome, 
          COALESCE(
            case to_char(parcela.""Data"", 'MM') when '01' THEN 'Janeiro' WHEN '02' THEN 'Fevereiro' WHEN '03' THEN 'Março' WHEN '04' THEN 'Abril' WHEN '05' THEN 'Maio' WHEN '06' THEN 'Junho' WHEN '07' THEN 'Julho' WHEN '08' THEN 'Agosto' WHEN '09' THEN 'Setembro' WHEN '10' THEN 'Outubro' WHEN '11' THEN 'Novembro' WHEN '12' THEN 'Dezembro' end, 
            'Total'
          ) AS competencia, 
          ROUND(
            CASE WHEN agend.""Tipo""= 'Debito' THEN parcela.""Valor""* -1 WHEN agend.""Tipo""= 'Credito' THEN parcela.""Valor""END, 
            2
          ) AS valor 
        FROM 
         ""Agendamento""agend 
          INNER JOIN""AgendamentoParcela""parcela ON agend.""Id""= parcela.""AgendamentoId""
          INNER JOIN""Categoria""ctg ON ctg.""Id""= agend.""CategoriaId""
          LEFT JOIN""Categoria""ctgPai ON ctgPai.""Id""= ctg.""CategoriaPaiId""
        WHERE 
          agend.""Deletado""= FALSE 
          AND parcela.""Deletado""= FALSE 
          AND to_char(parcela.""Data"", 'YYYY') = '{anoLiteral}' 
          AND agend.""OrganizacaoId""= '{OrganizacaoIdLiteral}' 
          AND ctg.""IgnorarMovimentacoes""= FALSE 
        UNION 
        SELECT 
          (
            'Planejado::' || COALESCE(ctgPai.""Nome"", 'Sem Pai') || '::' || ctg.""Nome""
          ) AS rowid, 
          'Planejado', 
          COALESCE(ctgPai.""Nome"", 'Sem Pai'), 
          ctg.""Nome"", 
          'Total', 
          ROUND(
            SUM(
              CASE WHEN agend.""Tipo""= 'Debito' THEN parcela.""Valor""* -1 WHEN agend.""Tipo""= 'Credito' THEN parcela.""Valor""END
            ), 
            2
          ) 
        FROM 
         ""Agendamento""agend 
          INNER JOIN""AgendamentoParcela""parcela ON agend.""Id""= parcela.""AgendamentoId""
          INNER JOIN""Categoria""ctg ON ctg.""Id""= agend.""CategoriaId""
          LEFT JOIN""Categoria""ctgPai ON ctgPai.""Id""= ctg.""CategoriaPaiId""
        WHERE 
          agend.""Deletado""= FALSE 
          AND parcela.""Deletado""= FALSE 
          AND to_char(parcela.""Data"", 'YYYY') = '{anoLiteral}' 
          AND agend.""OrganizacaoId""= '{OrganizacaoIdLiteral}' 
          AND ctg.""IgnorarMovimentacoes""= FALSE 
        GROUP BY 
          ctgPai.""Nome"", 
          ctg.""Nome""
      ) as tmp 
    group by 
      tmp.""rowid"", 
      tmp.""origem"", 
      tmp.""categoriapainome"", 
      tmp.""categorianome"", 
      tmp.""competencia""$$, 
      $$ 
    VALUES 
      ('Janeiro'), 
      ('Fevereiro'), 
      ('Março'), 
      ('Abril'), 
      ('Maio'), 
      ('Junho'), 
      ('Julho'), 
      ('Agosto'), 
      ('Setembro'), 
      ('Outubro'), 
      ('Novembro'), 
      ('Dezembro'), 
      ('Total') $$
  ) AS planejado(
    rowid text, origem text, CategoriaPaiNome text, 
    CategoriaNome text,""Janeiro""numeric, 
   ""Fevereiro""numeric,""Março""numeric, 
   ""Abril""numeric,""Maio""numeric, 
   ""Junho""numeric,""Julho""numeric, 
   ""Agosto""numeric,""Setembro""numeric, 
   ""Outubro""numeric,""Novembro""numeric, 
   ""Dezembro""numeric,""Total""numeric
  ) 
ORDER BY 
  CategoriaPaiNome, 
  CategoriaNome, 
  origem;
";

        var itens = await Contexto.FluxoCaixaItens.FromSqlRaw(cmdConsulta).ToListAsync();
        var fluxoCaixa = new FluxoCaixa(ano, itens);

        return new Tuple<FluxoCaixa, int>(fluxoCaixa, itens.Count);
    }

    public async Task<EvolucaoSaldo> GetEvolucaoSaldo(int ano, int mes, Guid OrganizacaoId, Guid? contaBancariaId = null)
        => await GetEvolucaoSaldo(ano, mes, OrganizacaoId, contaBancariaId.HasValue ? new[] { contaBancariaId.Value } : null);

    public async Task<EvolucaoSaldo> GetEvolucaoSaldo(int ano, int mes, Guid OrganizacaoId, Guid[] contasBancariasIds)
    {
        var result = new EvolucaoSaldo { Ano = ano, Mes = mes };
        var dataMesAtual = new DateTime(ano, mes, 1);
        var competenciaAtual = dataMesAtual.ToString("yyyyMM");


        // Obtém todas as parcelas agendadas para o mês
        var parcelasQuery = CarteiraContexto.AgendamentoParcelas
            .Include(p => p.Agendamento)
            .Where(p => !p.Deletado &&
                        !p.Agendamento.Deletado &&
                        p.Agendamento.OrganizacaoId == OrganizacaoId &&
                        (p.DataPagamento ?? p.Data).Year == ano &&
                        (p.DataPagamento ?? p.Data).Month == mes);

        if (contasBancariasIds != null && contasBancariasIds.Length > 0)
        {
            parcelasQuery = parcelasQuery.Where(p => p.ContaBancariaId.HasValue && contasBancariasIds.Contains(p.ContaBancariaId.Value));
        }

        var parcelas = await parcelasQuery.ToListAsync();

        // Obtém todos os movimentos bancários para o mês
        var movimentosQuery = CarteiraContexto.MovimentosBancarios
            .Where(m => m.Competencia == competenciaAtual &&
                        m.OrganizacaoId == OrganizacaoId &&
                        !m.Deletado &&
                        !(m.Categoria.IgnorarMovimentacoes || m.CentroClassificacao.IgnorarMovimentacoes));

        if (contasBancariasIds != null && contasBancariasIds.Length > 0)
        {
            movimentosQuery = movimentosQuery.Where(m => contasBancariasIds.Contains(m.ContaBancariaId));
        }

        var movimentos = await movimentosQuery.ToListAsync();

        // Cria um item para cada dia do mês
        var diasNoMes = DateTime.DaysInMonth(ano, mes);
        var saldoAcumuladoPlanejado = 0m;
        var saldoAcumuladoRealizado = 0m;

        for (int dia = 1; dia <= diasNoMes; dia++)
        {
            var data = new DateTime(ano, mes, dia);

            // Calcula o valor planejado para este dia
            var valorPlanejadoDia = parcelas
                .Where(p => p.Data.Date == data.Date)
                .Sum(p => p.Agendamento.Tipo == Definicao.Modelo.TipoMovimento.Credito
                    ? p.ValorPago ?? p.Valor
                    : -p.ValorPago ?? -p.Valor);

            // Calcula o valor realizado para este dia
            var valorRealizadoDia = movimentos
                .Where(m => m.DataMovimento.Date == data.Date)
                .Sum(m => m.ValorReal);

            saldoAcumuladoPlanejado += valorPlanejadoDia;
            saldoAcumuladoRealizado += valorRealizadoDia;

            result.Itens.Add(new EvolucaoSaldoDiario
            {
                Data = data,
                SaldoPlanejado = valorPlanejadoDia,
                SaldoRealizado = valorRealizadoDia,
                SaldoAcumuladoPlanejado = saldoAcumuladoPlanejado,
                SaldoAcumuladoRealizado = saldoAcumuladoRealizado
            });
        }

        return result;
    }

    /// <summary>
    /// Determina o dia do mês em que o movimento deve ser contabilizado no gráfico.
    /// Movimentos ocorridos antes do primeiro dia da competência são agrupados no dia 1
    /// e os ocorridos após o último dia são agrupados no último dia do mês.
    /// </summary>
    private static int CalcularDiaEfetivo(DateTime dataMovimento, DateTime primeiroDiaMes, int diasNoMes)
    {
        var data = dataMovimento.Date;

        if (data < primeiroDiaMes.Date)
            return 1;

        if (data > primeiroDiaMes.Date.AddDays(diasNoMes - 1))
            return diasNoMes;

        return data.Day;
    }

    public async Task<EvolucaoGastos> GetEvolucaoGastos(int ano, int mes, Guid OrganizacaoId, Guid? contaBancariaId = null)
        => await GetEvolucaoGastos(ano, mes, OrganizacaoId, contaBancariaId.HasValue ? new[] { contaBancariaId.Value } : null);

    public async Task<EvolucaoGastos> GetEvolucaoGastos(int ano, int mes, Guid OrganizacaoId, Guid[] contasBancariasIds)
    {
        var result = new EvolucaoGastos { Ano = ano, Mes = mes };

        var dataMesAtual = new DateTime(ano, mes, 1);
        var dataMesAnterior = dataMesAtual.AddMonths(-1);
        var competenciaAtual = dataMesAtual.ToString("yyyyMM");
        var competenciaAnterior = dataMesAnterior.ToString("yyyyMM");

        result.NomeMesAtual = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(mes);
        result.NomeMesAnterior = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dataMesAnterior.Month);

        // Obtém todos os movimentos de débito para o mês atual (usando DataMovimento)
        var gastosMesAtualQuery = CarteiraContexto.MovimentosBancarios
            .Include(m => m.Categoria)
            .Include(m => m.CentroClassificacao)
            .Where(m => m.OrganizacaoId == OrganizacaoId &&
                        m.Competencia == competenciaAtual &&
                        m.TipoMovimento == Definicao.Modelo.TipoMovimento.Debito &&
                        !m.Deletado &&
                        !(m.Categoria.IgnorarMovimentacoes || m.CentroClassificacao.IgnorarMovimentacoes));

        if (contasBancariasIds != null && contasBancariasIds.Length > 0)
        {
            gastosMesAtualQuery = gastosMesAtualQuery
                .Where(m => contasBancariasIds.Contains(m.ContaBancariaId));
        }

        var gastosMesAtual = await gastosMesAtualQuery.ToListAsync();

        // Obtém todos os movimentos de débito para o mês anterior (usando DataMovimento)
        var gastosMesAnteriorQuery = CarteiraContexto.MovimentosBancarios
            .Include(m => m.Categoria)
            .Include(m => m.CentroClassificacao)
            .Where(m => m.OrganizacaoId == OrganizacaoId &&
                        m.Competencia == competenciaAnterior &&
                        m.TipoMovimento == Definicao.Modelo.TipoMovimento.Debito &&
                        !m.Deletado &&
                        !(m.Categoria.IgnorarMovimentacoes || m.CentroClassificacao.IgnorarMovimentacoes));

        if (contasBancariasIds != null && contasBancariasIds.Length > 0)
        {
            gastosMesAnteriorQuery = gastosMesAnteriorQuery.Where(m => contasBancariasIds.Contains(m.ContaBancariaId));
        }

        var gastosMesAnterior = await gastosMesAnteriorQuery.ToListAsync();

        // Use o mês que tem mais dias para o gráfico
        var diasNoMesAtual = DateTime.DaysInMonth(ano, mes);
        var diasNoMesAnterior = DateTime.DaysInMonth(dataMesAnterior.Year, dataMesAnterior.Month);
        var totalDias = Math.Max(diasNoMesAtual, diasNoMesAnterior);

        // Agrupa os valores por dia efetivo, deslocando movimentos ocorridos fora
        // do mês de competência para o primeiro ou o último dia do mês.
        var gastosPorDiaMesAtual = gastosMesAtual
            .GroupBy(m => CalcularDiaEfetivo(m.DataMovimento, dataMesAtual, diasNoMesAtual))
            .ToDictionary(g => g.Key, g => g.Sum(m => m.Valor));

        var gastosPorDiaMesAnterior = gastosMesAnterior
            .GroupBy(m => CalcularDiaEfetivo(m.DataMovimento, dataMesAnterior, diasNoMesAnterior))
            .ToDictionary(g => g.Key, g => g.Sum(m => m.Valor));

        var gastosAcumuladosMesAtual = 0m;
        var gastosAcumuladosMesAnterior = 0m;

        for (int dia = 1; dia <= totalDias; dia++)
        {
            // Calcula gastos para este dia no mês atual
            decimal gastosDiaAtual = 0;
            if (dia <= diasNoMesAtual)
            {
                gastosPorDiaMesAtual.TryGetValue(dia, out gastosDiaAtual);
                gastosAcumuladosMesAtual += gastosDiaAtual;
            }

            // Calcula gastos para o mesmo dia no mês anterior
            decimal gastosDiaAnterior = 0;
            if (dia <= diasNoMesAnterior)
            {
                gastosPorDiaMesAnterior.TryGetValue(dia, out gastosDiaAnterior);
                gastosAcumuladosMesAnterior += gastosDiaAnterior;
            }

            result.Itens.Add(new EvolucaoGastosDiario
            {
                Data = dia <= diasNoMesAtual ? new DateTime(ano, mes, dia) : new DateTime(dataMesAnterior.Year, dataMesAnterior.Month, dia),
                Dia = dia,
                GastosMesAtual = gastosDiaAtual,
                GastosMesAnterior = gastosDiaAnterior,
                GastosAcumuladosMesAtual = dia <= diasNoMesAtual ? gastosAcumuladosMesAtual : null,
                GastosAcumuladosMesAnterior = gastosAcumuladosMesAnterior
            });
        }

        return result;
    }

    public async Task<EvolucaoCreditos> GetEvolucaoCreditos(int ano, int mes, Guid OrganizacaoId, Guid? contaBancariaId = null)
        => await GetEvolucaoCreditos(ano, mes, OrganizacaoId, contaBancariaId.HasValue ? new[] { contaBancariaId.Value } : null);

    public async Task<EvolucaoCreditos> GetEvolucaoCreditos(int ano, int mes, Guid OrganizacaoId, Guid[] contasBancariasIds)
    {
        var result = new EvolucaoCreditos { Ano = ano, Mes = mes };

        var dataMesAtual = new DateTime(ano, mes, 1);
        var dataMesAnterior = dataMesAtual.AddMonths(-1);
        var competenciaAtual = dataMesAtual.ToString("yyyyMM");
        var competenciaAnterior = dataMesAnterior.ToString("yyyyMM");

        result.NomeMesAtual = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(mes);
        result.NomeMesAnterior = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(dataMesAnterior.Month);

        var creditosMesAtualQuery = CarteiraContexto.MovimentosBancarios
            .Include(m => m.Categoria)
            .Include(m => m.CentroClassificacao)
            .Where(m => m.OrganizacaoId == OrganizacaoId &&
                        m.Competencia == competenciaAtual &&
                        m.TipoMovimento == Definicao.Modelo.TipoMovimento.Credito &&
                        !m.Deletado &&
                        !(m.Categoria.IgnorarMovimentacoes || m.CentroClassificacao.IgnorarMovimentacoes));

        if (contasBancariasIds != null && contasBancariasIds.Length > 0)
        {
            creditosMesAtualQuery = creditosMesAtualQuery
                .Where(m => contasBancariasIds.Contains(m.ContaBancariaId));
        }

        var creditosMesAtual = await creditosMesAtualQuery.ToListAsync();

        var creditosMesAnteriorQuery = CarteiraContexto.MovimentosBancarios
            .Include(m => m.Categoria)
            .Include(m => m.CentroClassificacao)
            .Where(m => m.OrganizacaoId == OrganizacaoId &&
                        m.Competencia == competenciaAnterior &&
                        m.TipoMovimento == Definicao.Modelo.TipoMovimento.Credito &&
                        !m.Deletado &&
                        !(m.Categoria.IgnorarMovimentacoes || m.CentroClassificacao.IgnorarMovimentacoes));

        if (contasBancariasIds != null && contasBancariasIds.Length > 0)
        {
            creditosMesAnteriorQuery = creditosMesAnteriorQuery.Where(m => contasBancariasIds.Contains(m.ContaBancariaId));
        }

        var creditosMesAnterior = await creditosMesAnteriorQuery.ToListAsync();

        var diasNoMesAtual = DateTime.DaysInMonth(ano, mes);
        var diasNoMesAnterior = DateTime.DaysInMonth(dataMesAnterior.Year, dataMesAnterior.Month);
        var totalDias = Math.Max(diasNoMesAtual, diasNoMesAnterior);

        // Agrupa os valores por dia efetivo, deslocando movimentos ocorridos fora
        // do mês de competência para o primeiro ou o último dia do mês.
        var creditosPorDiaMesAtual = creditosMesAtual
            .GroupBy(m => CalcularDiaEfetivo(m.DataMovimento, dataMesAtual, diasNoMesAtual))
            .ToDictionary(g => g.Key, g => g.Sum(m => m.Valor));

        var creditosPorDiaMesAnterior = creditosMesAnterior
            .GroupBy(m => CalcularDiaEfetivo(m.DataMovimento, dataMesAnterior, diasNoMesAnterior))
            .ToDictionary(g => g.Key, g => g.Sum(m => m.Valor));

        var creditosAcumuladosMesAtual = 0m;
        var creditosAcumuladosMesAnterior = 0m;

        for (int dia = 1; dia <= totalDias; dia++)
        {
            decimal creditosDiaAtual = 0;
            if (dia <= diasNoMesAtual)
            {
                creditosPorDiaMesAtual.TryGetValue(dia, out creditosDiaAtual);
                creditosAcumuladosMesAtual += creditosDiaAtual;
            }

            decimal creditosDiaAnterior = 0;
            if (dia <= diasNoMesAnterior)
            {
                creditosPorDiaMesAnterior.TryGetValue(dia, out creditosDiaAnterior);
                creditosAcumuladosMesAnterior += creditosDiaAnterior;
            }

            result.Itens.Add(new EvolucaoCreditosDiario
            {
                Data = dia <= diasNoMesAtual ? new DateTime(ano, mes, dia) : new DateTime(dataMesAnterior.Year, dataMesAnterior.Month, dia),
                Dia = dia,
                CreditosMesAtual = creditosDiaAtual,
                CreditosMesAnterior = creditosDiaAnterior,
                CreditosAcumuladosMesAtual = dia <= diasNoMesAtual ? creditosAcumuladosMesAtual : null,
                CreditosAcumuladosMesAnterior = creditosAcumuladosMesAnterior
            });
        }

        return result;
    }

    public async Task<EvolucaoSaldoPeriodo> GetEvolucaoSaldoPeriodo(DateTime dataInicial, DateTime dataFinal, Guid OrganizacaoId, Guid? contaBancariaId = null)
        => await GetEvolucaoSaldoPeriodo(dataInicial, dataFinal, OrganizacaoId, contaBancariaId.HasValue ? new[] { contaBancariaId.Value } : null);

    public async Task<EvolucaoSaldoPeriodo> GetEvolucaoSaldoPeriodo(DateTime dataInicial, DateTime dataFinal, Guid OrganizacaoId, Guid[] contasBancariasIds)
    {
        var result = new EvolucaoSaldoPeriodo
        {
            DataInicial = dataInicial,
            DataFinal = dataFinal
        };

        // Obtém as contas bancárias ativas, com todos os movimentos
        var contasQuery = CarteiraContexto.ContasBancarias
            .Include(c => c.Movimentos)
            .Where(c => c.OrganizacaoId == OrganizacaoId);

        if (contasBancariasIds != null && contasBancariasIds.Length > 0)
        {
            contasQuery = contasQuery.Where(c => contasBancariasIds.Contains(c.Id));
        }

        var contas = await contasQuery.ToListAsync();

        // Obtém TODAS as parcelas relevantes (para o gráfico/planejado)
        var contaIds = contas.Select(c => c.Id).ToList();
        var todasParcelas = await CarteiraContexto.AgendamentoParcelas
            .Include(p => p.Agendamento)
            .Where(p => !p.Deletado &&
                        !p.Agendamento.Deletado &&
                        (p.DataPagamento ?? p.Data).Date >= dataInicial.Date &&
                        (p.DataPagamento ?? p.Data).Date <= dataFinal.Date &&
                        p.Agendamento.OrganizacaoId == OrganizacaoId &&
                        (p.ContaBancariaId == null || contaIds.Contains(p.ContaBancariaId.Value)))
            .ToListAsync();

        // Primeiro, calcula o saldo REAL (apenas movimentos bancários) para cada dia,
        // usando exatamente a mesma lógica do AtualizarSaldos()
        var saldoRealPorDia = new Dictionary<DateTime, decimal>();
        DateTime hoje = DateTime.Today;

        foreach (var conta in contas)
        {
            // Para esta conta, calculamos o saldo começando do ValorSaldoInicial e avançando dia-a-dia
            decimal saldoConta = conta.ValorSaldoInicial;
            DateTime dataSaldoInicial = conta.DataSaldoInicial.Date;

            // Primeiro, precisamos ir do dataSaldoInicial até hoje, e depois do hoje até dataInicial/dataFinal
            var todosMovimentosConta = conta.Movimentos
                .Where(m => !m.Deletado)
                .OrderBy(m => m.DataMovimento)
                .ToList();

            // Vamos percorrer do dataSaldoInicial até a dataFinal (ou hoje, o que for mais longe)
            DateTime dataMaxima = new DateTime[] { dataFinal.Date, hoje.Date }.Max();
            var dataSaldo = dataSaldoInicial;
            for (dataSaldo = dataSaldoInicial; dataSaldo <= dataMaxima; dataSaldo = dataSaldo.AddDays(1))
            {
                // Adiciona os movimentos deste dia
                var movimentosDoDia = todosMovimentosConta
                    .Where(m => m.DataMovimento.Date == dataSaldo.Date);

                foreach (var mov in movimentosDoDia)
                {
                    saldoConta += mov.ValorReal;
                }

                // Se este dia estiver dentro do nosso período ou for <= hoje, registra
                if ((dataSaldo >= dataInicial.Date && dataSaldo <= dataFinal.Date) || dataSaldo <= hoje.Date)
                {
                    if (!saldoRealPorDia.ContainsKey(dataSaldo))
                        saldoRealPorDia[dataSaldo] = 0;

                    saldoRealPorDia[dataSaldo] += saldoConta;
                }
            }
        }

        // Agora, calculamos o saldo inicial total no dataInicial
        DateTime primeiroDia = dataInicial.Date;
        decimal saldoInicialTotal;

        // Quando o período é totalmente futuro, o saldo inicial deve partir do
        // saldo real atual (do último dia com movimento realizado) e ser acrescido
        // dos agendamentos/gastos previstos (parcelas não pagas) até o início do período.
        bool periodoFuturo = primeiroDia > hoje.Date;

        if (periodoFuturo)
        {
            decimal saldoBase = saldoRealPorDia.ContainsKey(hoje.Date)
                ? saldoRealPorDia[hoje.Date]
                : contas.Sum(c => c.ValorSaldoInicial) +
                  contas.SelectMany(c => c.Movimentos).Where(m => !m.Deletado).Sum(m => m.ValorReal);

            var previstosAntesInicio = await CarteiraContexto.AgendamentoParcelas
                .Include(p => p.Agendamento)
                .Where(p => !p.Deletado &&
                            !p.Agendamento.Deletado &&
                            p.DataPagamento == null &&
                            //p.Data.Date < primeiroDia &&
                            p.Data.Date < primeiroDia.Date &&
                            p.Data.Date > hoje.Date &&
                            p.Agendamento.OrganizacaoId == OrganizacaoId &&
                            (p.ContaBancariaId == null || contaIds.Contains(p.ContaBancariaId.Value)))
                .OrderBy(o => o.Data)
                .ToListAsync();

            saldoInicialTotal = saldoBase + previstosAntesInicio.Sum(p => p.ValorReal);
        }
        else if (saldoRealPorDia.ContainsKey(primeiroDia.AddDays(-1)))
        {
            saldoInicialTotal = saldoRealPorDia[primeiroDia.AddDays(-1)];
        }
        else
        {
            // Se não temos o dia anterior, calculamos o saldo inicial do primeiro dia
            saldoInicialTotal = contas.Sum(c => c.ValorSaldoInicial);

            // Adiciona todos os movimentos do DataSaldoInicial até o dia anterior ao primeiroDia
            foreach (var conta in contas)
            {
                var movimentosAteDiaAnterior = conta.Movimentos
                    .Where(m => !m.Deletado &&
                               m.DataMovimento.Date > conta.DataSaldoInicial.Date &&
                               m.DataMovimento.Date < primeiroDia);

                saldoInicialTotal += movimentosAteDiaAnterior.Sum(m => m.ValorReal);
            }
        }
        result.SaldoInicialTotal = saldoInicialTotal;

        // Agora preenchemos o resultado com todos os dias
        decimal saldoAcumulado = saldoInicialTotal;
        var dataParcela = dataInicial;
        for (dataParcela = dataInicial; dataParcela <= dataFinal; dataParcela = dataParcela.AddDays(1))
        {
            decimal saldoInicialDia = saldoAcumulado;

            // Movimentos realizados no dia (apenas MovimentoBancario)
            var movimentosDoDia = contas.SelectMany(c => c.Movimentos)
                .Where(m => !m.Deletado && m.DataMovimento.Date == dataParcela.Date);

            decimal? movimentosRealizadosDia = movimentosDoDia.Sum(m => m.ValorReal);
            if (movimentosRealizadosDia == 0 && dataParcela.Date > DateTime.Now.Date)
                movimentosRealizadosDia = null;

            // Movimentos planejados no dia (apenas parcelas, para o gráfico)
            var parcelas = todasParcelas
            .Where(p => p.Data.Date == dataParcela.Date)
            .ToList();
            decimal movimentosPlanejadosDia = parcelas.Sum(s => s.ValorReal);

            // Saldo final do dia - SE a data for <= hoje, usa o saldo real que calculamos!
            decimal saldoFinalDia;
            if (dataParcela.Date <= hoje.Date && saldoRealPorDia.ContainsKey(dataParcela.Date))
            {
                saldoFinalDia = saldoRealPorDia[dataParcela.Date];
            }
            else
            {
                // Para datas futuras, parte do saldo acumulado e evolui somando os
                // movimentos realizados e os agendamentos/gastos previstos (parcelas não pagas) do dia.
                decimal previstosDia = parcelas
                    .Where(p => p.DataPagamento == null)
                    .Sum(s => s.ValorReal);

                saldoFinalDia = saldoAcumulado + (movimentosRealizadosDia ?? 0) + previstosDia;
            }

            var item = new EvolucaoSaldoPeriodoDiario
            {
                Data = dataParcela,
                SaldoInicial = saldoInicialDia,
                MovimentosRealizados = movimentosRealizadosDia,
                MovimentosPlanejados = movimentosPlanejadosDia,
                SaldoFinal = saldoFinalDia
            };
            result.Itens.Add(item);

            saldoAcumulado = saldoFinalDia;
        }

        return result;
    }

    public async Task<GastosPorCategoriaPeriodo> GetGastosPorCategoriaPeriodo(DateTime dataInicial, DateTime dataFinal, Guid OrganizacaoId, Guid? contaBancariaId = null)
        => await GetGastosPorCategoriaPeriodo(dataInicial, dataFinal, OrganizacaoId, contaBancariaId.HasValue ? new[] { contaBancariaId.Value } : null);

    public async Task<GastosPorCategoriaPeriodo> GetGastosPorCategoriaPeriodo(DateTime dataInicial, DateTime dataFinal, Guid OrganizacaoId, Guid[] contasBancariasIds)
    {
        var result = new GastosPorCategoriaPeriodo
        {
            DataInicial = dataInicial,
            DataFinal = dataFinal
        };

        var gastosQuery = CarteiraContexto.MovimentosBancarios
            .Include(m => m.Categoria)
            .ThenInclude(c => c.CategoriaPai)
            .Where(m => m.OrganizacaoId == OrganizacaoId &&
                        m.DataMovimento.Date >= dataInicial.Date &&
                        m.DataMovimento.Date <= dataFinal.Date &&
                        m.TipoMovimento == Definicao.Modelo.TipoMovimento.Debito &&
                        !m.Deletado &&
                        !(m.Categoria.IgnorarMovimentacoes || m.CentroClassificacao.IgnorarMovimentacoes));

        if (contasBancariasIds != null && contasBancariasIds.Length > 0)
        {
            gastosQuery = gastosQuery.Where(m => contasBancariasIds.Contains(m.ContaBancariaId));
        }

        var gastos = await gastosQuery.ToListAsync();

        var itensAgrupados = gastos
            .GroupBy(m => new { m.CategoriaId, m.Categoria.Nome, CategoriaPaiNome = m.Categoria.CategoriaPai != null ? m.Categoria.CategoriaPai.Nome : null })
            .Select(g => new GastosPorCategoriaPeriodoItem
            {
                CategoriaId = g.Key.CategoriaId,
                CategoriaNome = g.Key.Nome,
                CategoriaPaiNome = g.Key.CategoriaPaiNome,
                Valor = g.Sum(m => m.Valor),
                QuantidadeMovimentos = g.Count()
            })
            .OrderByDescending(i => i.Valor)
            .ToList();

        result.Itens = itensAgrupados;
        result.TotalGastos = itensAgrupados.Sum(i => i.Valor);

        return result;
    }

    public async Task<MovimentoBancarioPeriodo> GetMovimentoBancarioPeriodo(DateTime dataInicial, DateTime dataFinal, Guid OrganizacaoId, Guid? contaBancariaId = null)
        => await GetMovimentoBancarioPeriodo(dataInicial, dataFinal, OrganizacaoId, contaBancariaId.HasValue ? new[] { contaBancariaId.Value } : null);

    public async Task<MovimentoBancarioPeriodo> GetMovimentoBancarioPeriodo(DateTime dataInicial, DateTime dataFinal, Guid OrganizacaoId, Guid[] contasBancariasIds)
    {
        var result = new MovimentoBancarioPeriodo
        {
            DataInicial = dataInicial,
            DataFinal = dataFinal
        };

        var movimentosQuery = CarteiraContexto.MovimentosBancarios
            .Include(m => m.ContaBancaria)
            .Include(m => m.Categoria)
            .ThenInclude(c => c.CategoriaPai)
            .Include(m => m.CentroClassificacao)
            .Include(m => m.Pessoa)
            .Where(m => m.OrganizacaoId == OrganizacaoId &&
                        !m.Deletado &&
                        !(m.Categoria.IgnorarMovimentacoes || m.CentroClassificacao.IgnorarMovimentacoes) &&
                        m.DataMovimento.Date >= dataInicial.Date &&
                        m.DataMovimento.Date <= dataFinal.Date);

        if (contasBancariasIds != null && contasBancariasIds.Length > 0)
        {
            movimentosQuery = movimentosQuery.Where(m => contasBancariasIds.Contains(m.ContaBancariaId));
        }

        var movimentos = await movimentosQuery
            .OrderBy(m => m.DataMovimento)
            .ThenBy(m => m.ContaBancaria.Nome)
            .ToListAsync();

        result.Itens = movimentos
            .Select(m => new MovimentoBancarioPeriodoItem
            {
                Id = m.Id,
                Data = m.DataMovimento,
                EhCredito = m.TipoMovimento == Definicao.Modelo.TipoMovimento.Credito,
                Descricao = m.Descricao,
                ContaBancariaNome = m.ContaBancaria != null ? m.ContaBancaria.Nome : null,
                CategoriaNome = m.Categoria != null ? m.Categoria.Nome : null,
                CategoriaPaiNome = m.Categoria != null && m.Categoria.CategoriaPai != null ? m.Categoria.CategoriaPai.Nome : null,
                CentroClassificacaoNome = m.CentroClassificacao != null ? m.CentroClassificacao.Nome : null,
                PessoaNome = m.Pessoa != null ? m.Pessoa.Nome : null,
                Valor = m.Valor,
                ValorReal = m.ValorReal
            })
            .ToList();

        result.TotalEntradas = result.Itens.Where(i => i.EhCredito).Sum(i => i.Valor);
        result.TotalSaidas = result.Itens.Where(i => !i.EhCredito).Sum(i => i.Valor);
        result.SaldoLiquido = result.TotalEntradas - result.TotalSaidas;

        // Saldo inicial e final do período, com a mesma lógica do relatório de Evolução de Saldo por Período
        var evolucaoSaldo = await GetEvolucaoSaldoPeriodo(dataInicial, dataFinal, OrganizacaoId, contasBancariasIds);
        result.SaldoInicial = evolucaoSaldo.SaldoInicialTotal;
        result.SaldoFinal = evolucaoSaldo.Itens.Count > 0
            ? evolucaoSaldo.Itens.Last().SaldoFinal
            : result.SaldoInicial + result.SaldoLiquido;

        return result;
    }
}
