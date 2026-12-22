// Relatório de Movimentos Bancários por período
// - Inicializador genérico de multi-seleção (reaproveitável)
// - Exports: Imprimir (printThis), CSV e HTML standalone
// CSP-safe: sem estilos/eventos inline; DOM construído via createElement.

function mcMultiSelect(config) {
    const wrapper = document.getElementById(config.wrapper);
    const display = document.getElementById(config.display);
    const dropdown = document.getElementById(config.dropdown);
    const placeholder = config.placeholder ? document.getElementById(config.placeholder) : null;
    const btnTodos = config.btnTodos ? document.getElementById(config.btnTodos) : null;
    const btnLimpar = config.btnLimpar ? document.getElementById(config.btnLimpar) : null;

    if (!wrapper || !display || !dropdown) return;

    const checkboxes = dropdown.querySelectorAll('input[type="checkbox"][name="' + config.checkboxName + '"]');

    function atualizarChips() {
        const selecionados = Array.from(checkboxes).filter(cb => cb.checked);
        display.querySelectorAll('.multi-select-chip').forEach(el => el.remove());

        if (selecionados.length === 0) {
            if (placeholder) placeholder.style.display = '';
            return;
        }

        if (placeholder) placeholder.style.display = 'none';

        selecionados.forEach(cb => {
            const label = dropdown.querySelector('label[for="' + cb.id + '"]');
            const texto = label ? label.textContent : cb.value.substring(0, 8);

            const chip = document.createElement('span');
            chip.className = 'multi-select-chip';

            const span = document.createElement('span');
            span.textContent = texto;
            chip.appendChild(span);

            const remover = document.createElement('button');
            remover.type = 'button';
            remover.setAttribute('aria-label', 'Remover ' + texto);
            remover.textContent = '\u00D7';
            remover.addEventListener('click', function (e) {
                e.stopPropagation();
                cb.checked = false;
                atualizarChips();
            });
            chip.appendChild(remover);

            display.insertBefore(chip, placeholder);
        });
    }

    display.addEventListener('click', function (e) {
        if (e.target.closest('button')) return;
        dropdown.classList.toggle('show');
    });

    document.addEventListener('click', function (e) {
        if (!wrapper.contains(e.target)) {
            dropdown.classList.remove('show');
        }
    });

    checkboxes.forEach(cb => cb.addEventListener('change', atualizarChips));

    if (btnTodos) {
        btnTodos.addEventListener('click', function () {
            checkboxes.forEach(cb => cb.checked = true);
            atualizarChips();
        });
    }

    if (btnLimpar) {
        btnLimpar.addEventListener('click', function () {
            checkboxes.forEach(cb => cb.checked = false);
            atualizarChips();
        });
    }

    atualizarChips();
}

function mbpFormatCurrency(value) {
    return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value || 0);
}

function mbpFormatDate(dateString) {
    const date = new Date(dateString);
    const dia = String(date.getDate()).padStart(2, '0');
    const mes = String(date.getMonth() + 1).padStart(2, '0');
    return `${dia}/${mes}/${date.getFullYear()}`;
}

function mbpEscapeHtml(value) {
    if (value === null || value === undefined) return '';
    return String(value)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;')
        .replace(/'/g, '&#39;');
}

function mbpCategoria(item) {
    if (item.CategoriaPaiNome) {
        return item.CategoriaPaiNome + ' / ' + (item.CategoriaNome || '');
    }
    return item.CategoriaNome || '';
}

function mbpGerarHTMLExportacao(relatorioData, dataInicialFormatada, dataFinalFormatada) {
    if (!relatorioData || !relatorioData.Itens || relatorioData.Itens.length === 0) return '';

    let linhas = '';
    for (const item of relatorioData.Itens) {
        const classe = item.EhCredito ? 'text-success' : 'text-danger';
        linhas += `
                                    <tr>
                                        <td>${mbpEscapeHtml(mbpFormatDate(item.Data))}</td>
                                        <td>${mbpEscapeHtml(item.ContaBancariaNome)}</td>
                                        <td>${mbpEscapeHtml(item.TipoDescricao)}</td>
                                        <td>${mbpEscapeHtml(item.Descricao)}</td>
                                        <td>${mbpEscapeHtml(mbpCategoria(item))}</td>
                                        <td>${mbpEscapeHtml(item.CentroClassificacaoNome)}</td>
                                        <td>${mbpEscapeHtml(item.PessoaNome)}</td>
                                        <td class="${classe}">${mbpFormatCurrency(item.ValorReal)}</td>
                                    </tr>`;
    }

    return `<!DOCTYPE html>
<html lang="pt-BR">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Movimentos Bancários</title>
    <style>
        * { box-sizing: border-box; margin: 0; padding: 0; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, 'Helvetica Neue', sans-serif; }
        body { background-color: #f8fafc; padding: 24px; }
        .container { max-width: 1200px; margin: 0 auto; background-color: white; border-radius: 16px; box-shadow: 0 1px 3px 0 rgba(0,0,0,0.1), 0 1px 2px -1px rgba(0,0,0,0.1); padding: 24px; }
        h1 { color: #1e293b; margin-bottom: 24px; border-bottom: 2px solid #4f46e5; padding-bottom: 12px; }
        .summary-card { background-color: #eef2ff; border-radius: 12px; padding: 16px; margin-bottom: 24px; border-left: 4px solid #4f46e5; }
        .summary-card p { color: #475569; font-size: 1.05rem; font-weight: 500; margin-bottom: 6px; }
        .summary-card strong { color: #1e293b; }
        table { width: 100%; border-collapse: collapse; border-radius: 12px; overflow: hidden; box-shadow: 0 1px 3px 0 rgba(0,0,0,0.1), 0 1px 2px -1px rgba(0,0,0,0.1); }
        thead { background: linear-gradient(to right, #4f46e5, #6366f1); }
        th { color: white; padding: 16px; font-weight: 600; text-align: left; }
        tbody tr:hover { background-color: #f8fafc; }
        td { padding: 14px 16px; border-bottom: 1px solid #e2e8f0; color: #1e293b; }
        .text-success { color: #10b981; font-weight: 500; }
        .text-danger { color: #ef4444; font-weight: 500; }
    </style>
</head>
<body>
    <div class="container">
        <h1>Movimentos Bancários - ${mbpEscapeHtml(dataInicialFormatada)} a ${mbpEscapeHtml(dataFinalFormatada)}</h1>
        <div class="summary-card">
            <p><strong>Saldo Inicial:</strong> ${mbpFormatCurrency(relatorioData.SaldoInicial)}</p>
            <p><strong>Total de Entradas:</strong> ${mbpFormatCurrency(relatorioData.TotalEntradas)}</p>
            <p><strong>Total de Saídas:</strong> ${mbpFormatCurrency(relatorioData.TotalSaidas)}</p>
            <p><strong>Saldo Líquido:</strong> ${mbpFormatCurrency(relatorioData.SaldoLiquido)}</p>
            <p><strong>Saldo Final:</strong> ${mbpFormatCurrency(relatorioData.SaldoFinal)}</p>
        </div>
        <table>
            <thead>
                <tr>
                    <th>Data</th>
                    <th>Conta</th>
                    <th>Tipo</th>
                    <th>Descrição</th>
                    <th>Categoria</th>
                    <th>Centro de Classificação</th>
                    <th>Pessoa</th>
                    <th>Valor</th>
                </tr>
            </thead>
            <tbody>${linhas}</tbody>
        </table>
    </div>
</body>
</html>`;
}

function mcInicializarMovimentoBancarioPeriodo(ctx) {
    const relatorioData = ctx.relatorioData;

    $(document).ready(function () {
        mcMultiSelect({
            wrapper: 'contasMultiSelectWrapper',
            display: 'contasMultiSelectDisplay',
            dropdown: 'contasMultiSelectDropdown',
            placeholder: 'contasMultiSelectPlaceholder',
            checkboxName: 'contasBancariasIds',
            btnTodos: 'selectAllContas',
            btnLimpar: 'clearAllContas'
        });

        $('#btnImprimir').on('click', function () {
            $('#divConteudoImpressao').printThis({
                importCSS: true,
                importStyle: true,
                printContainer: true,
                pageTitle: 'Movimentos Bancários'
            });
        });

        $('#btnExportarCSV').on('click', function () {
            const itens = relatorioData && Array.isArray(relatorioData.Itens) ? relatorioData.Itens : [];

            let csv = 'Data;Conta;Tipo;Descrição;Categoria;Centro de Classificação;Pessoa;Valor\n';
            itens.forEach(function (item) {
                const campos = [
                    mbpFormatDate(item.Data),
                    item.ContaBancariaNome || '',
                    item.TipoDescricao || '',
                    item.Descricao || '',
                    mbpCategoria(item),
                    item.CentroClassificacaoNome || '',
                    item.PessoaNome || '',
                    mbpFormatCurrency(item.ValorReal)
                ].map(function (valor) {
                    return '"' + String(valor).replace(/"/g, '""') + '"';
                });

                csv += campos.join(';') + '\n';
            });

            if (relatorioData) {
                csv += '\n';
                csv += ';;;Saldo Inicial;;;;"' + mbpFormatCurrency(relatorioData.SaldoInicial) + '"\n';
                csv += ';;;Total de Entradas;;;;"' + mbpFormatCurrency(relatorioData.TotalEntradas) + '"\n';
                csv += ';;;Total de Saídas;;;;"' + mbpFormatCurrency(relatorioData.TotalSaidas) + '"\n';
                csv += ';;;Saldo Líquido;;;;"' + mbpFormatCurrency(relatorioData.SaldoLiquido) + '"\n';
                csv += ';;;Saldo Final;;;;"' + mbpFormatCurrency(relatorioData.SaldoFinal) + '"\n';
            }

            const blob = new Blob(['\ufeff' + csv], { type: 'text/csv;charset=utf-8;' });
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = 'MovimentosBancarios.csv';
            link.click();
            window.URL.revokeObjectURL(url);
        });

        $('#btnExportarHTML').on('click', function () {
            const htmlContent = mbpGerarHTMLExportacao(relatorioData, ctx.dataInicialFormatada, ctx.dataFinalFormatada);
            if (!htmlContent) return;

            const blob = new Blob([htmlContent], { type: 'text/html;charset=utf-8;' });
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = 'MovimentosBancarios.html';
            link.click();
            window.URL.revokeObjectURL(url);
        });
    });
}
