(() => {
    let timer;
    let lastMessage = "";

    function report(message) {
        const status = document.getElementById("copy-status");
        if (!status) return;
        clearTimeout(timer);
        status.textContent = "";
        const announcement = message === lastMessage ? `${message}\u00a0` : message;
        lastMessage = message;
        requestAnimationFrame(() => { status.textContent = announcement; });
        timer = setTimeout(() => { status.textContent = ""; }, 3000);
    }

    document.addEventListener("click", async event => {
        if (!(event.target instanceof Element)) return;
        const button = event.target.closest("button.copy-symbol");
        if (!button || button.disabled) return;
        const code = Number(button.dataset.code);
        try {
            if (!Number.isInteger(code) || code < 0 || code > 0x10ffff || (code >= 0xd800 && code <= 0xdfff)) {
                throw new RangeError("Invalid Unicode scalar value.");
            }
            const isDecimal = button.dataset.copyFormat === "decimal";
            await navigator.clipboard.writeText(isDecimal ? `&#${code};` : String.fromCodePoint(code));
            report(isDecimal ? `Copied &#${code};` : `Copied U+${code.toString(16).toUpperCase().padStart(4, "0")}`);
        } catch (error) {
            console.error("Unable to copy the Unicode value.", error);
            report("Copy failed. Check clipboard permissions and use HTTPS.");
        }
    });
})();
