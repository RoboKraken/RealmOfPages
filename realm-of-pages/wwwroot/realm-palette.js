// Development-only colour picker for the five base colours in realm.css.
// Loaded by App.razor only when ASPNETCORE_ENVIRONMENT is Development.
// Open it with ?culori in the URL or Alt+Shift+C. Choices are kept in this browser
// (localStorage) until "Resetează"; "Copiază CSS" copies the :root block for realm.css.
(() => {
    const bases = [
        ["--moss", "Mușchi", "bara laterală, titluri"],
        ["--foxglove", "Degețel", "cartea în lectură, titlul nivelului"],
        ["--amber", "Licurici", "XP, recompense"],
        ["--toadstool", "Ciupercă", "butoane principale"],
        ["--lichen", "Licheni", "fundal"]
    ];
    const storeKey = "realm-palette";
    const openKey = "realm-palette-open";
    const root = document.documentElement;
    const defaults = Object.fromEntries(bases.map(([name]) =>
        [name, getComputedStyle(root).getPropertyValue(name).trim()]));
    const saved = JSON.parse(localStorage.getItem(storeKey) || "{}");
    for (const [name, value] of Object.entries(saved)) root.style.setProperty(name, value);

    const current = name => root.style.getPropertyValue(name).trim() || defaults[name];
    const css = () => ":root {\n" + bases.map(([name]) => `    ${name}: ${current(name)};`).join("\n") + "\n}";

    const panel = document.createElement("aside");
    panel.className = "palette";
    panel.setAttribute("aria-label", "Culori de bază (dezvoltare)");
    panel.innerHTML = `
        <style>
            .palette { position: fixed; right: 1rem; bottom: 1rem; z-index: 50; width: 17rem; padding: 1rem;
                border-radius: 14px; background: white; color: #1b2619; border: 1px solid #c9d2c4;
                box-shadow: 0 10px 30px -12px rgb(0 0 0 / .35); font: 14px/1.4 system-ui, sans-serif; }
            .palette[hidden] { display: none; }
            .palette h2 { font: 600 14px system-ui; margin: 0 0 .6rem; color: inherit; }
            .palette label { display: grid; grid-template-columns: 2.4rem 1fr; gap: 0 .6rem; align-items: center; margin: .45rem 0; color: inherit; font-size: 14px; }
            .palette label small { grid-column: 2; color: #5b6758; font-size: 12px; }
            .palette input[type=color] { grid-row: span 2; width: 2.4rem; height: 2.4rem; padding: 0; border: 1px solid #c9d2c4; border-radius: 8px; background: none; cursor: pointer; }
            .palette .actions { display: flex; flex-wrap: wrap; gap: .4rem; margin-top: .8rem; }
            .palette button { padding: .4rem .7rem; font-size: 13px; border-radius: 999px; }
        </style>
        <h2>Culori de bază</h2>
        ${bases.map(([name, label, use]) => `
            <label><input type="color" data-var="${name}" value="${current(name)}">${label} <small>${use}</small></label>`).join("")}
        <div class="actions">
            <button type="button" data-act="copy">Copiază CSS</button>
            <button type="button" class="secondary" data-act="reset">Resetează</button>
            <button type="button" class="secondary" data-act="close">Închide</button>
        </div>`;

    panel.addEventListener("input", e => {
        const name = e.target.dataset.var;
        if (!name) return;
        root.style.setProperty(name, e.target.value);
        const next = JSON.parse(localStorage.getItem(storeKey) || "{}");
        next[name] = e.target.value;
        localStorage.setItem(storeKey, JSON.stringify(next));
    });
    panel.addEventListener("click", async e => {
        const act = e.target.dataset.act;
        if (act === "copy") {
            await navigator.clipboard.writeText(css());
            e.target.textContent = "Copiat";
            setTimeout(() => e.target.textContent = "Copiază CSS", 1500);
        } else if (act === "reset") {
            localStorage.removeItem(storeKey);
            for (const [name] of bases) root.style.removeProperty(name);
            panel.querySelectorAll("input[type=color]").forEach(input => input.value = defaults[input.dataset.var]);
        } else if (act === "close") {
            toggle(false);
        }
    });

    const toggle = open => {
        panel.hidden = !open;
        localStorage.setItem(openKey, open ? "1" : "0");
    };
    toggle(new URLSearchParams(location.search).has("culori") || localStorage.getItem(openKey) === "1");
    document.addEventListener("keydown", e => {
        if (e.altKey && e.shiftKey && e.code === "KeyC") toggle(panel.hidden);
    });
    document.body.append(panel);
})();
