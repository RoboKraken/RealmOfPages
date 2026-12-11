window.realmRequest = async (url, method, payload) => {
    const response = await fetch(url, {
        method,
        headers: { "X-Realm-Request": "1", "Content-Type": "application/json" },
        body: payload == null ? undefined : JSON.stringify(payload)
    });
    const body = await response.text();
    const data = body && response.headers.get("content-type")?.includes("json")
        ? JSON.parse(body)
        : null;
    return { status: response.status, data };
};

// Guide words: like a lexicon's running head, name the first and last
// section heading currently in view.
(() => {
    let queued = false;
    const clean = text => text.replace(/\s+/g, " ").trim();
    const update = () => {
        queued = false;
        const target = document.getElementById("guide-words");
        if (!target) return;
        const top = (document.querySelector(".top")?.getBoundingClientRect().bottom ?? 0) + 4;
        const visible = [...document.querySelectorAll("main :is(h1, h2):not(.plate *)")]
            .filter(h => {
                const box = h.getBoundingClientRect();
                return box.height > 0 && box.bottom > top && box.top < window.innerHeight;
            })
            .map(h => clean(h.textContent))
            .filter(Boolean);
        const first = visible[0];
        const last = visible[visible.length - 1];
        const html = !first ? "" : first === last
            ? `<b></b>`
            : `<b></b><span class="sep">—</span><b></b>`;
        if (target.dataset.words === `${first}|${last}`) return;
        target.dataset.words = `${first}|${last}`;
        target.innerHTML = html;
        const words = target.querySelectorAll("b");
        if (words[0]) words[0].textContent = first;
        if (words[1]) words[1].textContent = last;
    };
    const queue = () => { if (!queued) { queued = true; requestAnimationFrame(update); } };
    addEventListener("scroll", queue, { passive: true });
    addEventListener("resize", queue);
    new MutationObserver(queue).observe(document.documentElement, { childList: true, subtree: true });
})();
