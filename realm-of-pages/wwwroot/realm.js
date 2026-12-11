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
