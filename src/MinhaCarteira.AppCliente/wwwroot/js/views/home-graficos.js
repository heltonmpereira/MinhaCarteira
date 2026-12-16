// Gráficos da Home (Chart.js) — consomem os tokens do design system (data-bs-theme).
(function () {
    let gastosInstance = null;
    let evolucaoInstance = null;
    let modoEvolucao = 'mes';
    // Janelas por mês selecionado + período, carregadas sob demanda: { "202607|12": [...], "202607|24": [...] }.
    let evolucaoMensalCache = {};
    let evolucaoMensalPromise = {};

    const CORES_CATEGORIA = [
        '#4f46e5', '#10b981', '#f59e0b', '#ef4444', '#8b5cf6',
        '#06b6d4', '#ec4899', '#84cc16', '#f97316', '#6366f1',
        '#14b8a6', '#eab308', '#dc2626', '#a855f7', '#0ea5e9'
    ];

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
            incomePrevista: cssVar('--mc-incomePrevista', '#16634a'),
            expensePrevista: cssVar('--mc-expensePrevista', '#dc7626'),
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

    function chaveData(data) {
        if (typeof data === 'string') {
            const correspondencia = /^(\d{4}-\d{2}-\d{2})/.exec(data);
            if (correspondencia) return correspondencia[1];
        }

        const dataConvertida = new Date(data);
        if (Number.isNaN(dataConvertida.getTime())) return null;
        return dataConvertida.getFullYear() + '-' +
            String(dataConvertida.getMonth() + 1).padStart(2, '0') + '-' +
            String(dataConvertida.getDate()).padStart(2, '0');
    }

    const marcadorDiaAtual = {
        id: 'marcadorDiaAtual',
        afterDraw: function (chart, args, options) {
            const indice = options.indice;
            if (!Number.isInteger(indice) || indice < 0 || indice >= chart.data.labels.length) return;

            //const x = chart.scales.x.getPixelForValue(indice);
            //const area = chart.chartArea;
            //const contexto = chart.ctx;

            //contexto.save();
            //contexto.strokeStyle = options.cor;
            //contexto.fillStyle = options.cor;
            //contexto.lineWidth = 1.5;
            //contexto.setLineDash([4, 4]);
            //contexto.beginPath();
            //contexto.moveTo(x, area.top);
            //contexto.lineTo(x, area.bottom);
            //contexto.stroke();
            //contexto.setLineDash([]);
            //contexto.font = '600 11px sans-serif';
            //contexto.textAlign = 'center';
            //contexto.textBaseline = 'top';
            //contexto.fillText('Hoje', x, area.top + 3);
            //contexto.restore();
        }
    };

    function desenharGastosCategoria(canvas) {
        if (!canvas || typeof Chart === 'undefined') return;

        const gastos = lerJson(canvas.dataset.gastos);
        if (!gastos || !gastos.Itens || gastos.Itens.length === 0) return;

        if (gastosInstance) { gastosInstance.destroy(); gastosInstance = null; }

        const p = paleta();
        const itens = gastos.Itens;

        gastosInstance = new Chart(canvas.getContext('2d'), {
            type: 'doughnut',
            data: {
                labels: itens.map(function (i) { return i.CaminhoCompleto || i.CategoriaNome; }),
                datasets: [{
                    data: itens.map(function (i) { return i.Valor; }),
                    backgroundColor: itens.map(function (_, i) { return CORES_CATEGORIA[i % CORES_CATEGORIA.length]; }),
                    borderColor: isDark() ? '#161c26' : '#ffffff',
                    borderWidth: 2
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '58%',
                plugins: {
                    legend: {
                        position: 'right',
                        labels: { usePointStyle: true, pointStyle: 'circle', boxWidth: 8, padding: 12, color: p.muted }
                    },
                    tooltip: Object.assign(tooltipBase(p), {
                        callbacks: {
                            label: function (ctx) {
                                const total = ctx.dataset.data.reduce(function (a, b) { return a + (b || 0); }, 0);
                                const pct = total ? ((ctx.raw / total) * 100).toFixed(1) : '0';
                                return ' ' + ctx.label + ': ' + formatarMoeda(ctx.raw) + ' (' + pct + '%)';
                            }
                        }
                    })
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

        const hoje = new Date();
        const chaveHoje = chaveData(hoje);
        const mesAtual = String(hoje.getFullYear()) + String(hoje.getMonth() + 1).padStart(2, '0');
        const indiceHoje = canvas.dataset.mes === mesAtual
            ? itens.findIndex(function (item) { return chaveData(item.Data) === chaveHoje; })
            : -1;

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
                        data: itens.map(function (i, indice) {
                            return indiceHoje >= 0 && indice > indiceHoje ? null : i.SaldoAcumuladoRealizado;
                        }),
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
                    tooltip: Object.assign(tooltipBase(p), {
                        filter: function (ctx) { return ctx.raw !== null && ctx.raw !== undefined; }
                    }),
                    marcadorDiaAtual: { indice: indiceHoje, cor: p.primary }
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
                            callback: function (valor) {
                                let naoFormatarMoeda = valor > 1000 || valor < -1000;
                                return naoFormatarMoeda ? valor / 1000 + "k" : formatarMoeda(valor);
                            }
                        }
                    }
                }
            },
            plugins: [marcadorDiaAtual]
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
                        label: 'Receitas Realizadas',
                        data: dados.map(function (item) { return item.receitasRealizadas; }),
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
                        label: 'Despesas Realizadas',
                        data: dados.map(function (item) { return item.despesasRealizadas; }),
                        borderColor: p.expense,
                        backgroundColor: hexParaRgba(p.expense, 0.12),
                        fill: false,
                        tension: 0.3,
                        borderWidth: 2.5,
                        pointRadius: 3,
                        pointHoverRadius: 6,
                        pointBackgroundColor: p.expense
                    },
                    {
                        label: 'Despesas Previstas',
                        data: dados.map(function (item) { return item.despesasPrevistas; }),
                        borderColor: p.expensePrevista,
                        backgroundColor: hexParaRgba(p.expense, 0.12),
                        fill: false,
                        tension: 0.3,
                        borderWidth: 2.5,
                        borderDash: [6, 4],
                        pointRadius: 3,
                        pointHoverRadius: 6,
                        pointBackgroundColor: p.expense,
                        hidden: true
                    },
                    {
                        label: 'Receitas Previstas',
                        data: dados.map(function (item) { return item.receitasPrevistas; }),
                        borderColor: p.incomePrevista,
                        backgroundColor: hexParaRgba(p.income, 0.12),
                        fill: false,
                        tension: 0.3,
                        borderWidth: 2.5,
                        borderDash: [6, 4],
                        pointRadius: 3,
                        pointHoverRadius: 6,
                        pointBackgroundColor: p.income,
                        hidden: true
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
        // Sincroniza com a aba ativa (o partial volta para "Mês atual" ao trocar de mês).
        const abaAtiva = document.querySelector('.mc-chart__tab.is-active');
        if (abaAtiva) modoEvolucao = abaAtiva.dataset.periodo;

        if (modoEvolucao === 'mes') {
            desenharEvolucao(canvas);
            return;
        }

        // 6 meses reaproveita a janela de 12; 24 tem a sua própria janela (buscada só a pedido).
        const janela = modoEvolucao === '24' ? 24 : 12;
        const exibir = modoEvolucao === '6' ? 6 : janela;
        const mes = canvas.dataset.mes || '';
        const chave = mes + '|' + janela;

        if (evolucaoMensalCache[chave]) {
            desenharEvolucaoMensal(canvas, evolucaoMensalCache[chave].slice(-exibir));
            return;
        }

        const url = canvas.dataset.urlMensal;
        if (!url) {
            return;
        }

        definirCarregandoTabs(true);
        carregarEvolucaoMensal(url, mes, janela)
            .then(function (data) {
                // O servidor devolve a janela terminando no mês selecionado.
                if (data) desenharEvolucaoMensal(canvas, data.slice(-exibir));
            })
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
        const canvasGastos = document.getElementById('graficoGastosCategoriaMes');
        if (canvasGastos) desenharGastosCategoria(canvasGastos);

        const canvasEvolucao = document.getElementById('graficoEvolucaoSaldo');
        if (canvasEvolucao) desenharEvolucaoPorModo(canvasEvolucao);

        prefetchEvolucaoMensal();   // <- aquece o cache após desenhar
    }

    function carregarEvolucaoMensal(url, mes, meses) {
        const chave = mes + '|' + meses;

        if (evolucaoMensalCache[chave]) return Promise.resolve(evolucaoMensalCache[chave]);
        if (evolucaoMensalPromise[chave]) return evolucaoMensalPromise[chave];

        const params = new URLSearchParams();
        if (mes) params.set('id', mes);
        params.set('meses', meses);

        evolucaoMensalPromise[chave] = fetch(url + '?' + params.toString(), { headers: { 'X-Requested-With': 'XMLHttpRequest' } })
            .then(response => response.json())
            .then(data => {
                evolucaoMensalCache[chave] = data;
                return data;
            })
            .catch(function () { return null; })
            .finally(function () { evolucaoMensalPromise[chave] = null; });

        return evolucaoMensalPromise[chave];
    }

    function prefetchEvolucaoMensal() {
        // Só no modo "mês": pré-busca os 12 meses do mês selecionado. Os 24 meses ficam sob demanda.
        if (modoEvolucao !== 'mes') return;

        const canvas = document.getElementById('graficoEvolucaoSaldo');
        const url = canvas && canvas.dataset.urlMensal;
        if (!url) return;

        const mes = canvas.dataset.mes || '';
        const disparar = function () { carregarEvolucaoMensal(url, mes, 12); };

        // Adia para não competir com o primeiro render da página.
        if (window.requestIdleCallback) {
            window.requestIdleCallback(disparar, { timeout: 2000 });
        } else {
            setTimeout(disparar, 300);
        }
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
