/*
 * Rascunho local (localStorage) para formulários de cadastro/edição.
 * Ativado em formulários marcados com o atributo [data-rascunho].
 * Salva automaticamente os campos editáveis, oferece restauração/descarte
 * do rascunho e limpa o registro após o envio bem-sucedido do formulário.
 */
(function () {
    "use strict";

    var INTERVALO_SALVAR = 500;
    var PREFIXO = "mc-rascunho:";

    function chaveRascunho(form) {
        var id = form.querySelector('[name="Id"]');
        var identificador = id && id.value ? id.value : "novo";
        return PREFIXO + window.location.pathname.toLowerCase() + ":" + identificador;
    }

    function ehSerializavel(elemento) {
        var tipo = (elemento.type || "").toLowerCase();

        if (!elemento.name || elemento.disabled) return false;
        if (tipo === "file" || tipo === "submit" || tipo === "button" ||
            tipo === "reset" || tipo === "textarea") return false;
        if (elemento.name.indexOf("__") === 0) return false;

        // Campos de metadados de anexos (podem conter base64) não entram no rascunho.
        if (elemento.name.toLowerCase().indexOf("arquivo") >= 0) return false;

        return true;
    }

    function campos(form) {
        return Array.prototype.slice
            .call(form.querySelectorAll("input, select"))
            .filter(ehSerializavel);
    }

    function coletar(form) {
        var dados = {};
        campos(form).forEach(function (elemento) {
            var tipo = (elemento.type || "").toLowerCase();
            if (tipo === "checkbox") {
                dados[elemento.name] = elemento.checked ? "1" : "0";
            } else if (tipo === "radio") {
                if (elemento.checked) dados[elemento.name] = elemento.value;
            } else {
                dados[elemento.name] = elemento.value;
            }
        });
        return dados;
    }

    function aplicar(form, dados) {
        campos(form).forEach(function (elemento) {
            if (!Object.prototype.hasOwnProperty.call(dados, elemento.name)) return;

            var tipo = (elemento.type || "").toLowerCase();
            var valor = dados[elemento.name];

            if (tipo === "checkbox") {
                elemento.checked = valor === "1";
            } else if (tipo === "radio") {
                elemento.checked = elemento.value === valor;
            } else {
                elemento.value = valor;
            }
        });
    }

    function montarAviso(form, aoDescartar) {
        var aviso = document.createElement("div");
        aviso.className = "alert alert-warning d-flex align-items-center justify-content-between gap-2";
        aviso.setAttribute("role", "status");

        var texto = document.createElement("span");
        texto.innerHTML = '<i class="fa fa-clock-rotate-left"></i> Rascunho não enviado restaurado.';
        aviso.appendChild(texto);

        var botao = document.createElement("button");
        botao.type = "button";
        botao.className = "btn btn-sm btn-outline-secondary";
        botao.textContent = "Descartar rascunho";
        botao.addEventListener("click", function () {
            try { localStorage.removeItem(chaveRascunho(form)); } catch (e) { }
            if (aoDescartar) aoDescartar();
            aviso.remove();
        });
        aviso.appendChild(botao);

        return aviso;
    }

    function iniciar(form) {
        var chave = chaveRascunho(form);
        var salvarAgendado = null;
        var submetido = false;

        function agendarSalvar() {
            if (salvarAgendado) clearTimeout(salvarAgendado);
            salvarAgendado = setTimeout(function () {
                try { localStorage.setItem(chave, JSON.stringify(coletar(form))); } catch (e) { }
            }, INTERVALO_SALVAR);
        }

        var bruto = null;
        try { bruto = localStorage.getItem(chave); } catch (e) { }

        if (bruto) {
            try {
                aplicar(form, JSON.parse(bruto));
                form.insertBefore(montarAviso(form), form.firstChild);
            } catch (e) { }
        }

        form.addEventListener("input", agendarSalvar);
        form.addEventListener("change", agendarSalvar);
        form.addEventListener("submit", function () { submetido = true; });

        window.addEventListener("pagehide", function () {
            if (submetido) {
                try { localStorage.removeItem(chave); } catch (e) { }
            }
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        var formularios = document.querySelectorAll("form[data-rascunho]");
        Array.prototype.forEach.call(formularios, iniciar);
    });
})();
