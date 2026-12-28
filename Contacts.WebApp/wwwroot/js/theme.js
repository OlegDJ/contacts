const savedTheme = localStorage.getItem("theme");
const systemTheme = window.matchMedia("(prefers-color-scheme: dark)").matches
    ? "dark" : "light";
document.documentElement.setAttribute("data-bs-theme", savedTheme ?? systemTheme);

document.addEventListener("click", event => {
    if (!event.target.closest("#theme-toggle")) return;

    const root = document.documentElement;
    const newTheme = root.getAttribute("data-bs-theme") === "dark" ? "light" : "dark";
    root.setAttribute("data-bs-theme", newTheme);
    localStorage.setItem("theme", newTheme);
});