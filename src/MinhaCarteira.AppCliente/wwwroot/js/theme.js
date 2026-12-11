function readCookie(n) {
    return (n = new RegExp('(?:^|;\\s*)' + ('' + n).replace(/[-[\]{}()*+?.,\\^$|#\s]/g, '\\$&') + '=([^;]*)').exec(document.cookie)) && n[1];
}

const sun = window.siteRoot + "/img/dark.png";
const moon = window.siteRoot + "/img/light.png"
var theme = readCookie("__cokTheme");
if (theme === null || theme === 'null' || theme === undefined)
    theme = "dark";

// Atualiza o destaque dos botões de tema exibidos no menu do usuário.
function mcDestacarTema() {
    document.querySelectorAll('.mc-theme-mode').forEach(function (item) {
        var ativo = item.getAttribute('data-theme-mode') === theme;
        item.classList.toggle('is-active', ativo);
        item.setAttribute('aria-pressed', ativo ? 'true' : 'false');
    });
}

// Aplica (e persiste) um tema específico.
function mcDefinirTema(novoTema) {
    if (novoTema !== "light" && novoTema !== "dark") return;

    theme = novoTema;
    switchTheme(theme === "dark");

    const themeIcon = document.getElementById("theme-icon");
    if (themeIcon) themeIcon.src = theme === "dark" ? sun : moon;

    const daysToExpire = new Date(2147483647 * 1000).toUTCString();
    document.cookie = "__cokTheme=" + theme + ";secure;samesite=strict;path=/;expires=" + daysToExpire;

    mcDestacarTema();
}

// Botão da navbar: alterna entre claro e escuro.
function setTheme() {
    mcDefinirTema(theme === "dark" ? "light" : "dark");
}

$(document).ready(function () {
    const container = document.getElementsByClassName("theme-container")[0];
    if (container) container.addEventListener("click", setTheme);

    // Seleção explícita de tema no menu do usuário.
    document.addEventListener('click', function (evento) {
        if (!evento.target || !evento.target.closest) return;
        const opcao = evento.target.closest('.mc-theme-mode');
        if (opcao === null) return;

        evento.preventDefault();
        mcDefinirTema(opcao.getAttribute('data-theme-mode'));
    });

    mcDestacarTema();
});

// Aplica o tema apenas alternando o atributo data-bs-theme (cores vêm dos tokens)
// e a classe .dark-mode no body (compatibilidade com o AdminLTE).
function switchTheme(dark) {
    const newTheme = dark ? "dark" : "light";

    document.documentElement.setAttribute("data-bs-theme", newTheme);

    if (newTheme === "dark") {
        document.body.classList.add("dark-mode");
    } else {
        document.body.classList.remove("dark-mode");
    }

    // Dispatch a custom event when theme changes
    const event = new CustomEvent('themeChanged', { detail: { theme: newTheme } });
    document.dispatchEvent(event);
}