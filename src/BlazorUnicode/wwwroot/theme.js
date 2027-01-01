(() => {
    const key = "unicode-color-scheme";
    const meta = document.querySelector('meta[name="color-scheme"]');
    const systemDark = window.matchMedia("(prefers-color-scheme: dark)");

    function apply(value) {
        meta.content = value === "light" || value === "dark" ? value : "light dark";
    }

    try {
        apply(localStorage.getItem(key));
    } catch (error) {
        console.warn("Unable to read the saved color theme.", error);
    }

    systemDark.addEventListener("change", () => {
        if (meta.content === "light dark") {
            apply(null);
        }
    });

    document.addEventListener("click", event => {
        if (!(event.target instanceof Element) || !event.target.closest("[data-theme-toggle]")) return;

        const current = meta.content === "light dark" ? (systemDark.matches ? "dark" : "light") : meta.content;
        const next = current === "dark" ? "light" : "dark";
        const followsSystem = (systemDark.matches ? "dark" : "light") === next;

        apply(followsSystem ? null : next);
        try {
            if (followsSystem) localStorage.removeItem(key);
            else localStorage.setItem(key, next);
        } catch (error) {
            console.warn("Unable to save the color theme.", error);
        }
    });

    window.addEventListener("storage", event => {
        if (event.key === key || event.key === null) apply(event.newValue);
    });
})();
