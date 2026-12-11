// Gráficos da Home (Chart.js) — consomem os tokens do design system (data-bs-theme).
(function () {
    let fluxoInstance = null;
    let evolucaoInstance = null;
    let modoEvolucao = 'mes';
    let evolucaoMensalCache = null;

    function cssVar(nome, fallback) {
        const valor = getComputedStyle(document.documentElement).getPropertyValue(nome);
        return (valor && valor.trim()) || fallback;
    }

    function isDark() {
        return document.documentElement.getAttribute('data-bs-theme') === 'dark';
    }

    function formatarMoeda(valor) {
        return (valor === null || valor === undefined ? 0 : valor)
            .toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
    }

    function hexParaRgba(cor, alpha) {
        const m = /^#([0-9a-f]{3}|[0-9a-f]{6})$/i.exec((cor || '').trim());
        if (!m) return cor;
        let hex = m[1];
        if (hex.length === 3) hex = hex.split('').map(c => c + c).join('');
        const num = parseInt(hex, 16);
        const r = (num >> 16) & 255;
        const g = (num >> 8) & 255;
        const b = num & 255;
        return `rgba(${r}, ${g}, ${b}, ${alpha})`;
    }

    function paleta() {
        return {
            income: cssVar('--mc-income', '#16a34a'),
            expense: cssVar('--mc-expense', '#dc2626'),
            primary: cssVar('--mc-primary', '#2f6bff'),
            muted: cssVar('--mc-text-muted', '#6b7688'),
            border: cssVar('--mc-border', '#e2e7f0'),
            grid: isDark() ? 'rgba(148, 163, 184, 0.18)' : 'rgba(100, 116, 139, 0.14)'
        };
    }

    function tooltipBase(p) {
        return {
            enabled: true,
            backgroundColor: isDark() ? 'rgba(22, 28, 38, 0.98)' : 'rgba(31, 41, 55, 0.96)',
            titleColor: '#ffffff',
            bodyColor: '#e5e7eb',
            borderColor: p.border,
            borderWidth: 1,
            cornerRadius: 12,
            padding: 12,
            usePointStyle: true,
            displayColors: true,
            callbacks: {
                label: function (ctx) {
                    return ' ' + ctx.dataset.label + ': ' + formatarMoeda(ctx.raw);
                }
            }
        };
    }

    function legendaBase(p, estilo) {
        return {
            position: 'bottom',
            labels: {
                usePointStyle: true,
                pointStyle: estilo,
                boxWidth: 8,
                padding: 16,
                color: p.muted
            }
        };
    }

    function lerJson(dataset) {
        if (!dataset) return null;
        try {
            return JSON.parse(dataset);
        } catch (e) {
            return null;
        }
    }

    function desenharFluxo(canvas) {
        if (!canvas || typeof Chart === 'undefined') return;

        const resumo = lerJson(canvas.dataset.resumo);
        if (!resumo) return;

        if (fluxoInstance) {
            fluxoInstance.destroy();
            fluxoInstance = null;
        }

        const p = paleta();

        fluxoInstance = new Chart(canvas.getContext('2d'), {
            type: 'bar',
            data: {
                labels: ['Previsto', 'Realizado'],
                datasets: [
                    {
                        label: 'Entradas',
                        data: [resumo.ReceitasPrevistas, resumo.ReceitasRealizadas],
                        backgroundColor: p.income,
                        borderRadius: 8,
                        maxBarThickness: 46
                    },
                    {
                        label: 'Saídas',
                        data: [resumo.DespesasPrevistas, resumo.DespesasRealizadas],
                        backgroundColor: p.expense,
                        borderRadius: 8,
                        maxBarThickness: 46
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: legendaBase(p, 'circle'),
                    tooltip: tooltipBase(p)
                },
                scales: {
                    x: {
                        grid: { display: false },
                        ticks: { color: p.muted }
                    },
                    y: {
                        beginAtZero: true,
                        grid: { color: p.grid },
                        ticks: {
                            color: p.muted,
                            callback: function (valor) { return formatarMoeda(valor / 1000 + "k"); }
                        }
                    }
                }
            }
        });
    }

    function desenharEvolucao(canvas) {
        if (!canvas || typeof Chart === 'undefined') return;

        const evolucao = lerJson(canvas.dataset.evolucao);
        if (!evolucao || !evolucao.Itens || evolucao.Itens.length === 0) return;

        if (evolucaoInstance) {
            evolucaoInstance.destroy();
            evolucaoInstance = null;
        }

        const p = paleta();
        const itens = evolucao.Itens;
        const labels = itens.map(function (item) {
            return new Date(item.Data).toLocaleDateString('pt-BR', { day: '2-digit', month: '2-digit' });
        });

        evolucaoInstance = new Chart(canvas.getContext('2d'), {
            type: 'line',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Saldo realizado',
                        data: itens.map(function (i) { return i.SaldoAcumuladoRealizado; }),
                        borderColor: p.primary,
                        backgroundColor: hexParaRgba(p.primary, 0.12),
                        fill: true,
                        tension: 0.3,
                        borderWidth: 2.5,
                        pointRadius: 0,
                        pointHoverRadius: 5,
                        pointBackgroundColor: p.primary
                    },
                    {
                        label: 'Saldo planejado',
                        data: itens.map(function (i) { return i.SaldoAcumuladoPlanejado; }),
                        borderColor: p.income,
                        fill: false,
                        tension: 0.3,
                        borderWidth: 2,
                        borderDash: [6, 4],
                        pointRadius: 0,
                        pointHoverRadius: 5,
                        pointBackgroundColor: p.income
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: legendaBase(p, 'line'),
                    tooltip: tooltipBase(p)
                },
                scales: {
                    x: {
                        grid: { display: false },
                        ticks: { color: p.muted, autoSkip: true, maxTicksLimit: 10 }
                    },
                    y: {
                        grid: { color: p.grid },
                        ticks: {
                            color: p.muted,
                            callback: function (valor) { return formatarMoeda(valor / 1000 + "k"); }
                        }
                    }
                }
            }
        });
    }

    function desenharEvolucaoMensal(canvas, dados) {
        if (evolucaoInstance) {
            evolucaoInstance.destroy();
            evolucaoInstance = null;
        }

        const p = paleta();

        evolucaoInstance = new Chart(canvas.getContext('2d'), {
            type: 'line',
            data: {
                labels: dados.map(function (item) { return item.rotulo; }),
                datasets: [
                    {
                        label: 'Receitas',
                        data: dados.map(function (item) { return item.receitas; }),
                        borderColor: p.income,
                        backgroundColor: hexParaRgba(p.income, 0.12),
                        fill: false,
                        tension: 0.3,
                        borderWidth: 2.5,
                        pointRadius: 3,
                        pointHoverRadius: 6,
                        pointBackgroundColor: p.income
                    },
                    {
                        label: 'Despesas',
                        data: dados.map(function (item) { return item.despesas; }),
                        borderColor: p.expense,
                        backgroundColor: hexParaRgba(p.expense, 0.12),
                        fill: false,
                        tension: 0.3,
                        borderWidth: 2.5,
                        pointRadius: 3,
                        pointHoverRadius: 6,
                        pointBackgroundColor: p.expense
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: legendaBase(p, 'line'),
                    tooltip: tooltipBase(p)
                },
                scales: {
                    x: {
                        grid: { display: false },
                        ticks: {
                            color: p.muted,
                            autoSkip: true,
                            maxTicksLimit: 12
                        }
                    },
                    y: {
                        grid: { color: p.grid },
                        ticks: {
                            color: p.muted,
                            callback: function (valor) { return formatarMoeda(valor / 1000 + "k"); }
                        }
                    }
                }
            }
        });
    }

    function desenharEvolucaoPorModo(canvas) {
        if (modoEvolucao === 'mes') {
            desenharEvolucao(canvas);
            return;
        }

        const meses = modoEvolucao === '6' ? 6 : 12;

        if (evolucaoMensalCache) {
            desenharEvolucaoMensal(canvas, evolucaoMensalCache.slice(-meses));
            return;
        }

        const url = canvas.dataset.urlMensal;
        if (!url) {
            return;
        }

        definirCarregandoTabs(true);
        fetch(url + '?meses=12', { headers: { 'X-Requested-With': 'XMLHttpRequest' } })
            .then(response => response.json())
            .then(data => {
                evolucaoMensalCache = data;
                desenharEvolucaoMensal(canvas, data.slice(-meses));
            })
            .catch(function () { /* silencioso */ })
            .finally(function () { definirCarregandoTabs(false); });
    }

    function definirCarregandoTabs(busy) {
        const tabs = document.querySelector('.mc-chart__tabs');
        if (tabs) tabs.setAttribute('aria-busy', busy ? 'true' : 'false');

        document.querySelectorAll('.mc-chart__tab').forEach(function (b) {
            b.disabled = busy;                       // evita clique duplo durante o load
            if (busy && b.classList.contains('is-active')) {
                b.setAttribute('aria-busy', 'true');  // spinner só no botão ativo
            } else {
                b.removeAttribute('aria-busy');
            }
        });
    }

    function desenharTudo() {
        const canvasFluxo = document.getElementById('graficoFluxoMes');
        if (canvasFluxo) desenharFluxo(canvasFluxo);

        const canvasEvolucao = document.getElementById('graficoEvolucaoSaldo');
        if (canvasEvolucao) desenharEvolucaoPorModo(canvasEvolucao);
    }

    window.mcCriarGraficosHome = desenharTudo;

    document.addEventListener('themeChanged', desenharTudo);

    document.addEventListener('click', function (e) {
        const btn = e.target.closest('.mc-chart__tab');
        if (!btn) return;

        modoEvolucao = btn.dataset.periodo;
        document.querySelectorAll('.mc-chart__tab').forEach(function (b) {
            const ativo = b === btn;
            b.classList.toggle('is-active', ativo);
            b.setAttribute('aria-selected', ativo ? 'true' : 'false');
        });

        const canvas = document.getElementById('graficoEvolucaoSaldo');
        if (canvas) desenharEvolucaoPorModo(canvas);
    });

})();
