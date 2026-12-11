let ehErro = $(".alert").hasClass("alert-danger");
let tempo = ehErro ? 27000 : 1500;

function isEmpty(val) {
    return val === undefined || val == null || val.length <= 0 || val === NaN || val === "";
}

/* Toast: feedback efêmero, acessível e CSP-safe (sem estilos/eventos inline) */
var MC_TOAST_ICONES = {
    success: 'fa-circle-check',
    error: 'fa-circle-exclamation',
    warning: 'fa-triangle-exclamation',
    info: 'fa-circle-info'
};

function mcToast(mensagem, opcoes) {
    opcoes = opcoes || {};
    var tipo = opcoes.tipo || 'info';
    var duracao = typeof opcoes.duracao === 'number' ? opcoes.duracao : 4000;

    var stack = document.querySelector('.mc-toast-stack');
    if (!stack) {
        stack = document.createElement('div');
        stack.className = 'mc-toast-stack';
        stack.setAttribute('aria-live', 'polite');
        stack.setAttribute('aria-atomic', 'false');
        document.body.appendChild(stack);
    }

    var toast = document.createElement('div');
    toast.className = 'mc-toast mc-toast--' + tipo;

    var icone = document.createElement('i');
    icone.className = 'fa ' + (MC_TOAST_ICONES[tipo] || MC_TOAST_ICONES.info) + ' mc-toast__icon';
    icone.setAttribute('aria-hidden', 'true');

    var corpo = document.createElement('div');
    corpo.className = 'mc-toast__body';

    if (opcoes.titulo) {
        var titulo = document.createElement('span');
        titulo.className = 'mc-toast__title';
        titulo.textContent = opcoes.titulo;
        corpo.appendChild(titulo);
    }

    var texto = document.createElement('span');
    texto.textContent = mensagem;
    corpo.appendChild(texto);

    var fechar = document.createElement('button');
    fechar.type = 'button';
    fechar.className = 'mc-toast__close';
    fechar.setAttribute('aria-label', 'Fechar');
    fechar.innerHTML = '<i class="fa fa-xmark" aria-hidden="true"></i>';

    function remover() {
        if (!toast.parentNode) return;
        toast.classList.add('mc-toast--leaving');
        setTimeout(function () {
            if (toast.parentNode) toast.parentNode.removeChild(toast);
        }, 200);
    }

    fechar.addEventListener('click', remover);

    toast.appendChild(icone);
    toast.appendChild(corpo);
    toast.appendChild(fechar);
    stack.appendChild(toast);

    if (duracao > 0) {
        setTimeout(remover, duracao);
    }

    return toast;
}

window.mcToast = mcToast;

$("#btnImprimir").on("click", function () {
    $('#divTabelaPrincipal').printThis({
        importCSS: true,
        importStyle: true
    });
});

$(".alert-dismissible")
    .fadeTo(tempo, 150)
    .slideUp(150, function () {
        $("alert").slideUp(150);
    });

document.addEventListener('DOMContentLoaded', function () {
    let btnLoginVoltar = document.getElementById('btnLoginVoltar');
    if (btnLoginVoltar !== null) {
        btnLoginVoltar.addEventListener('click', () => { history.back(); });
    }

    let btnAdicionarOpcaoFiltro = document.getElementById('btnAdicionarFiltro');
    if (btnAdicionarOpcaoFiltro !== null) {
        btnAdicionarOpcaoFiltro.addEventListener('click', () => { adicionarOpcaoFiltro(); });
    }

    let botoesRemoverFiltro = document.getElementsByClassName('removerFiltro');
    if (botoesRemoverFiltro !== null) {
        Array.from(botoesRemoverFiltro).forEach(function (element) {
            element.addEventListener('click', () => {
                var filtroId = element.getAttribute('aria-id');
                removerFiltro(parseInt(filtroId));
            });
        });
    }

    let selRelacionamentoFiltros = document.getElementsByClassName('relacionamento');
    if (selRelacionamentoFiltros !== null) {
        Array.from(selRelacionamentoFiltros).forEach(function (element) {
            element.addEventListener('change', () => {
                //var filtroId = element.getAttribute('aria-id');
                atualizaRelacionamentoFiltros(element);
            });
        });
    }


    let btnConciliarParcelasMonitor = document.getElementById('btnConciliarParcelasMonitor');
    if (btnConciliarParcelasMonitor !== null) {
        btnConciliarParcelasMonitor.addEventListener('click', conciliarParcelasAPartirMonitores);
    }

    let btnLimparFiltros = document.getElementById('btnLimparFiltros');
    if (btnLimparFiltros !== null) {
        btnLimparFiltros.addEventListener('click', limparFiltros);
    }

    let chkTipoMovimentoDebito = document.getElementById('tipoMovimentoDebito');
    if (chkTipoMovimentoDebito !== null) {
        chkTipoMovimentoDebito.addEventListener('click', () => { return false; });
    }
    let chkTipoMovimentoCredito = document.getElementById('tipoMovimentoCredito');
    if (chkTipoMovimentoCredito !== null) {
        chkTipoMovimentoCredito.addEventListener('click', () => { return false; });
    }

    let chkTipoRecorrenciaSemanal = document.getElementById('tipoRecorrenciaSemanal');
    if (chkTipoRecorrenciaSemanal !== null) {
        chkTipoRecorrenciaSemanal.addEventListener('click', () => { return false; });
    }
    let chkTipoRecorrenciaMensal = document.getElementById('tipoRecorrenciaMensal');
    if (chkTipoRecorrenciaMensal !== null) {
        chkTipoRecorrenciaMensal.addEventListener('click', () => { return false; });
    }
    let chkTipoRecorrenciaAnual = document.getElementById('tipoRecorrenciaAnual');
    if (chkTipoRecorrenciaAnual !== null) {
        chkTipoRecorrenciaAnual.addEventListener('click', () => { return false; });
    }

    let chkTipoParcelaUnica = document.getElementById('tipoParcelaUnica');
    if (chkTipoParcelaUnica !== null) {
        chkTipoParcelaUnica.addEventListener('click', () => { return false; });
        chkTipoParcelaUnica.addEventListener('change', () => { definirTipoParcelas(chkTipoParcelaUnica.id); });
    }
    let chkTipoParcelaRecorrente = document.getElementById('tipoParcelaRecorrente');
    if (chkTipoParcelaRecorrente !== null) {
        chkTipoParcelaRecorrente.addEventListener('click', () => { return false; });
        chkTipoParcelaRecorrente.addEventListener('change', () => { definirTipoParcelas(chkTipoParcelaRecorrente.id); });
    }
    let chkTipoParcelaParcelada = document.getElementById('tipoParcelaParcelada');
    if (chkTipoParcelaParcelada !== null) {
        chkTipoParcelaParcelada.addEventListener('click', () => { return false; });
        chkTipoParcelaParcelada.addEventListener('change', () => { definirTipoParcelas(chkTipoParcelaParcelada.id); });
    }
});

$(function () {
    $('[data-toggle="tooltip"]').tooltip()
})

//if ('serviceWorker' in navigator) {
//    navigator.serviceWorker
//        .register(window.siteRoot + '/js/service-worker.js')
//        .then(function () {
//            //console.log('Service Worker Registered');
//        });
//}

function gravarEstadoMenu(valor) {
    const daysToExpire = new Date(2147483647 * 1000).toUTCString();
    document.cookie = "__cokSideBar=" + valor + ";secure;samesite=strict;path=/;expires=" + daysToExpire;
}

let btnRemover = document.getElementById('btnRemover');
if (btnRemover !== null) {
    btnRemover.addEventListener('click', (e) => {
        if (!confirm('Você tem certeza que deseja remover este registro?'))
            e.preventDefault();
    });
}

/* Menu lateral: modos "expandido", "recolhido" e "auto".
   - "expandido"/"recolhido" são escolhas explícitas do usuário (no desktop) e ficam no cookie.
   - "auto" acompanha a largura: expandido no desktop e oculto no mobile.
   - Em telas mobile o menu fica sempre oculto (off-canvas) e só aparece pelo botão
     hamburger/"Mais"; nesse caso a preferência do desktop não é alterada. */
var MC_SIDEBAR_BREAKPOINT = 992;
var MC_SIDEBAR_MODO_PADRAO = 'auto';

function mcEhMobile() {
    return window.innerWidth <= MC_SIDEBAR_BREAKPOINT;
}

function mcLerModoMenu() {
    var valor = (document.cookie.match(/(?:^|;\s*)__cokSideBar=([^;]+)/) || [])[1];
    if (valor) valor = decodeURIComponent(valor);

    // Compatibilidade com valores antigos gravados como classe.
    if (valor === 'sidebar-open') return 'expandido';
    if (valor === 'sidebar-collapse') return 'recolhido';

    return (valor === 'expandido' || valor === 'recolhido' || valor === 'auto')
        ? valor
        : MC_SIDEBAR_MODO_PADRAO;
}

var mcSidebarModo = mcLerModoMenu();

// Aplica o modo ao body. No mobile não faz nada: o off-canvas é controlado pelo AdminLTE.
function mcAplicarModoMenu() {
    if (mcEhMobile()) return;

    var body = document.body;
    if (mcSidebarModo === 'recolhido') {
        body.classList.add('sidebar-collapse');
    } else {
        body.classList.remove('sidebar-collapse', 'sidebar-closed');
    }
}

// Atualiza o destaque do seletor exibido no menu do usuário.
function mcDestacarModoMenu() {
    document.querySelectorAll('.mc-sidebar-mode').forEach(function (item) {
        var ativo = item.getAttribute('data-sidebar-mode') === mcSidebarModo;
        item.classList.toggle('is-active', ativo);
        item.setAttribute('aria-pressed', ativo ? 'true' : 'false');
    });
}

// Define o modo a partir do seletor do menu do usuário (e persiste a escolha).
function mcDefinirModoMenu(modo) {
    if (modo !== 'expandido' && modo !== 'recolhido' && modo !== 'auto') return;

    mcSidebarModo = modo;
    gravarEstadoMenu(modo);
    mcDestacarModoMenu();
    mcAplicarModoMenu();
}

// Seletor no menu do usuário.
document.addEventListener('click', function (evento) {
    if (!evento.target || !evento.target.closest) return;
    var opcao = evento.target.closest('.mc-sidebar-mode');
    if (opcao === null) return;

    evento.preventDefault();
    mcDefinirModoMenu(opcao.getAttribute('data-sidebar-mode'));
});

// Cliques no hamburger/botão "Mais".
// No desktop, em modos explícitos a escolha passa a valer; em "auto" alterna só momentaneamente.
document.addEventListener('click', function (evento) {
    if (!evento.target || !evento.target.closest) return;
    if (evento.target.closest('[data-widget="pushmenu"]') === null) return;
    if (mcEhMobile()) return;
    if (mcSidebarModo === 'auto') return;

    // O AdminLTE já alternou a classe antes deste handler; o body reflete o novo estado.
    mcSidebarModo = document.body.classList.contains('sidebar-collapse')
        ? 'recolhido'
        : 'expandido';
    gravarEstadoMenu(mcSidebarModo);
    mcDestacarModoMenu();
});

// Após o resize estabilizar, reaplica o modo (vence o autoCollapse do AdminLTE).
var mcSidebarResizeTimer = null;
window.addEventListener('resize', function () {
    clearTimeout(mcSidebarResizeTimer);
    mcSidebarResizeTimer = setTimeout(mcAplicarModoMenu, 250);
});

// Estado inicial (o AdminLTE inicializa o PushMenu no window.load).
$(function () {
    mcDestacarModoMenu();
    mcAplicarModoMenu();
});

function fallbackCopyTextToClipboard(text) {
    var textArea = document.createElement("textarea");
    textArea.value = text;

    // Avoid scrolling to bottom
    textArea.style.top = "0";
    textArea.style.left = "0";
    textArea.style.position = "fixed";

    document.body.appendChild(textArea);
    textArea.focus();
    textArea.select();

    try {
        var successful = document.execCommand('copy');
        var msg = successful ? 'successful' : 'unsuccessful';
        console.log('Fallback: Copying text command was ' + msg);
        mcToast(successful ? 'Detalhes copiados para a área de transferência.' : 'Não foi possível copiar os detalhes.',
            { tipo: successful ? 'success' : 'error' });
    } catch (err) {
        console.error('Fallback: Oops, unable to copy', err);
        mcToast('Não foi possível copiar os detalhes.', { tipo: 'error' });
    }

    document.body.removeChild(textArea);
}
function copyTextToClipboard(text) {
    if (!navigator.clipboard) {
        fallbackCopyTextToClipboard(text);
        return;
    }
    navigator.clipboard.writeText(text).then(function () {
        console.log('Async: Copying to clipboard was successful!');
        mcToast('Detalhes copiados para a área de transferência.', { tipo: 'success' });
    }, function (err) {
        console.error('Async: Could not copy text: ', err);
        mcToast('Não foi possível copiar os detalhes.', { tipo: 'error' });
    });
}

var copiarDetalhesErro = document.querySelector('.btn-copiar-detalhes');
if (copiarDetalhesErro !== null) {
    copiarDetalhesErro.addEventListener('click', function (event) {
        copyTextToClipboard($('#txtDetalhesErro').val());
    });
}

function definirIconesColunas() {
    var ordenacao = $("#Ordenacao").val().split(",").filter(n => n);
    if (!ordenacao.length) return;

    $(".table").find("thead").find("th").each(function () {
        if ($(this).find("i").length) {
            var nomeColuna = $(this).find("a").attr('id');

            if (ordenacao.indexOf(nomeColuna) > -1) {
                $(this).find("i").remove();
                $(this).prepend("<i class='fas fa-sort-up'></i>");
            } else if (ordenacao.indexOf(nomeColuna + " desc") > -1) {
                $(this).find("i").remove();
                $(this).prepend("<i class='fas fa-sort-down'></i>");
            }
        }
    });
}

$(document).ready(function () {
    //definirIconesColunas();
});