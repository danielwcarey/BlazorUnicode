(() => {
    const reloadKey = "blazorunicode-startup-reload";
    const retryDelays = [300, 1000, 2500];
    let recoveryStarted = false;

    async function loadResource(uri, integrity) {
        for (let attempt = 0; ; attempt++) {
            try {
                const response = await fetch(uri, { cache: "no-cache", integrity });
                if (!response.ok) throw new Error(`HTTP ${response.status} loading ${uri}`);
                return response;
            } catch (error) {
                if (attempt === retryDelays.length) {
                    recover(error);
                    throw error;
                }
                console.warn(`Retrying startup resource ${uri}.`, error);
                await new Promise(resolve => setTimeout(resolve, retryDelays[attempt]));
            }
        }
    }

    function showFailure(error) {
        console.error("Unable to start Unicode Explorer.", error);
        const errorUi = document.getElementById("blazor-error-ui");
        document.getElementById("startup-error-message").textContent =
            "The application could not start. Check your connection and select Reload.";
        errorUi.style.display = "block";
        errorUi.setAttribute("role", "alert");
    }

    function recover(error) {
        if (recoveryStarted) return;
        recoveryStarted = true;
        try {
            if (!sessionStorage.getItem(reloadKey)) {
                sessionStorage.setItem(reloadKey, "1");
                console.warn("Reloading once to recover from a failed startup resource.", error);
                location.reload();
                return;
            }
        } catch (storageError) {
            console.warn("Unable to store the startup recovery marker.", storageError);
        }
        showFailure(error);
    }

    if (!window.Blazor) {
        showFailure(new Error("Blazor startup script could not be loaded."));
        return;
    }

    Blazor.start({
        loadBootResource(type, name, defaultUri, integrity) {
            if (type === "dotnetjs" || !integrity) return null;
            return loadResource(defaultUri, integrity);
        }
    }).then(() => {
        try {
            sessionStorage.removeItem(reloadKey);
        } catch (error) {
            console.warn("Unable to clear the startup recovery marker.", error);
        }
    }).catch(error => {
        if (!recoveryStarted) showFailure(error);
    });
})();
