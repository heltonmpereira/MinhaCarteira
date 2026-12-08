(function () {
    'use strict';

    function copiar(texto) {
        if (!texto) return;
        if (typeof copyTextToClipboard === 'function') {
            copyTextToClipboard(texto);
            return;
        }
        if (navigator.clipboard) {
            navigator.clipboard.writeText(texto);
        }
    }

    var botaoLink = document.querySelector('.btn-copiar-convite');
    if (botaoLink !== null) {
        botaoLink.addEventListener('click', function () {
            var campo = document.getElementById('txtLinkConvite');
            copiar(campo ? campo.value : '');
        });
    }

    document.querySelectorAll('.btn-copiar-convite-item').forEach(function (botao) {
        botao.addEventListener('click', function () {
            copiar(botao.getAttribute('data-link'));
        });
    });
})();
