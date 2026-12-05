function readCookie(n) {
    return (n = new RegExp('(?:^|;\\s*)' + ('' + n).replace(/[-[\]{}()*+?.,\\^$|#\s]/g, '\\$&') + '=([^;]*)').exec(document.cookie)) && n[1];
}

const sun = window.siteRoot + "/img/dark.png";
const moon = window.siteRoot + "/img/light.png"
var theme = readCookie("__cokTheme");
if (theme === null || theme === 'null' || theme === undefined)
    theme = "dark";

$(document).ready(function () {
    const container = document.getElementsByClassName("theme-container")[0];
    container.addEventListener("click", setTheme);
});

function setTheme() {
    const themeIcon = document.getElementById("theme-icon");
    switchTheme(theme === "light");

    switch (theme) {
        case "dark":
            themeIcon.src = moon;
            theme = "light";
            break;
        case "light":
            themeIcon.src = sun;
            theme = "dark";
            break;
    }

    const daysToExpire = new Date(2147483647 * 1000).toUTCString();
    document.cookie = "__cokTheme=" + theme + ";secure;samesite=strict;path=/;expires=" + daysToExpire;
}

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