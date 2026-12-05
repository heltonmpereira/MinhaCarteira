// Barra de meses compartilhada (_PartialMeses.cshtml).
// Cuida da navegação por setas/pílulas/botão "Mês atual" e centraliza a pílula ativa.
(function () {
    'use strict';

    function mesAtualChave() {
        var hoje = new Date();
        return hoje.getFullYear().toString() + ('0' + (hoje.getMonth() + 1)).slice(-2);
    }

    function deslocarMes(chave, passo) {
        var ano = parseInt(chave.substring(0, 4), 10);
        var mes = parseInt(chave.substring(4, 6), 10) - 1 + passo;
        var data = new Date(ano, mes, 1);
        return data.getFullYear().toString() + ('0' + (data.getMonth() + 1)).slice(-2);
    }

    function pilulaAtiva(barra) {
        return barra.querySelector('.mc-monthbar__pill--active');
    }

    function centralizar(barra) {
        if (!barra) {
            return;
        }

        var track = barra.querySelector('.mc-monthbar__track');
        var ativa = pilulaAtiva(barra);

        if (!track || !ativa || track.scrollWidth <= track.clientWidth) {
            return;
        }

        var trackRect = track.getBoundingClientRect();
        var ativaRect = ativa.getBoundingClientRect();
        var delta = (ativaRect.left + (ativaRect.width / 2)) - (trackRect.left + (trackRect.width / 2));

        var maxScroll = track.scrollWidth - track.clientWidth;
        var target = Math.max(0, Math.min(track.scrollLeft + delta, maxScroll));

        var semAnimacao = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        track.scrollTo({ left: target, behavior: semAnimacao ? 'auto' : 'smooth' });
    }

    function centralizarTodas() {
        document.querySelectorAll('[data-mc-monthbar]').forEach(centralizar);
    }

    function marcarAtiva(barra, chave) {
        barra.querySelectorAll('.mc-monthbar__pill').forEach(function (pilula) {
            var ativa = pilula.getAttribute('data-mc-month') === chave;

            pilula.classList.toggle('mc-monthbar__pill--active', ativa);

            if (ativa) {
                pilula.setAttribute('aria-current', 'true');
            } else {
                pilula.removeAttribute('aria-current');
            }
        });
    }

    function trocarMes(barra, chave) {
        var ativa = pilulaAtiva(barra);

        if (ativa && ativa.getAttribute('data-mc-month') === chave) {
            return;
        }

        // Cada tela define o comportamento (navegação ou carga AJAX).
        if (typeof window.mcMesCallback === 'function') {
            window.mcMesCallback(chave);
            return;
        }

        // Comportamento padrão: apenas marca a pílula selecionada.
        marcarAtiva(barra, chave);
        centralizar(barra);
    }

    document.addEventListener('click', function (event) {
        var alvo = event.target;

        if (!alvo || typeof alvo.closest !== 'function') {
            return;
        }

        var barra = alvo.closest('[data-mc-monthbar]');

        if (!barra) {
            return;
        }

        var pilula = alvo.closest('[data-mc-month]');
        var seta = alvo.closest('[data-mc-month-nav]');
        var hoje = alvo.closest('[data-mc-month-today]');
        var chave = null;

        if (pilula) {
            chave = pilula.getAttribute('data-mc-month');
        } else if (seta) {
            var ativa = pilulaAtiva(barra);

            if (ativa) {
                chave = deslocarMes(ativa.getAttribute('data-mc-month'), parseInt(seta.getAttribute('data-mc-month-nav'), 10));
            }
        } else if (hoje) {
            chave = mesAtualChave();
        } else {
            return;
        }

        if (chave) {
            event.preventDefault();
            trocarMes(barra, chave);
        }
    });

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', centralizarTodas);
    } else {
        centralizarTodas();
    }

    // Em telas que recarregam a barra via AJAX (Home), recentraliza após cada carga.
    if (window.jQuery) {
        window.jQuery(document).on('ajaxComplete', centralizarTodas);
    }

    window.mcMonthbarCentralizar = centralizarTodas;
})();
