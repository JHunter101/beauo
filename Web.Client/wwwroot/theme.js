window.beauoTheme = {
    getThemePreference: function () {
        const stored = localStorage.getItem("beauo-theme");
        if (stored === "light" || stored === "dark") {
            return stored;
        }

        return window.matchMedia("(prefers-color-scheme: dark)").matches
            ? "dark"
            : "light";
    },
    setThemePreference: function (theme) {
        if (theme === "light" || theme === "dark") {
            localStorage.setItem("beauo-theme", theme);
        }
    }
};
