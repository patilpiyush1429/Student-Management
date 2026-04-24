const storageKeys = {
    token: "sms.token",
    user: "sms.user"
};

function getToken() {
    return localStorage.getItem(storageKeys.token);
}

function setAuth(authResponse) {
    localStorage.setItem(storageKeys.token, authResponse.token);
    localStorage.setItem(storageKeys.user, JSON.stringify(authResponse));
}

function getCurrentUser() {
    const rawValue = localStorage.getItem(storageKeys.user);
    return rawValue ? JSON.parse(rawValue) : null;
}

function clearAuth() {
    localStorage.removeItem(storageKeys.token);
    localStorage.removeItem(storageKeys.user);
}

function requireAuth() {
    if (getToken()) {
        return true;
    }

    window.location.href = "/index.html";
    return false;
}

function setStatusMessage(elementId, message, type = "danger") {
    const element = document.getElementById(elementId);
    if (!element) {
        return;
    }

    element.className = `status-message text-${type}`;
    element.textContent = message ?? "";
}

async function apiRequest(url, options = {}) {
    const headers = { ...(options.headers ?? {}) };
    const token = getToken();

    if (token) {
        headers.Authorization = `Bearer ${token}`;
    }

    if (options.body && !headers["Content-Type"]) {
        headers["Content-Type"] = "application/json";
    }

    const response = await fetch(url, { ...options, headers });
    const contentType = response.headers.get("content-type") ?? "";
    const hasJsonBody = contentType.includes("application/json");
    const payload = hasJsonBody ? await response.json() : null;

    if (response.status === 401) {
        clearAuth();
        window.location.href = "/index.html";
        throw new Error("Your session has expired. Please log in again.");
    }

    if (!response.ok) {
        const validationErrors = Array.isArray(payload?.errors) ? payload.errors.join(" ") : "";
        const details = payload?.details ? ` ${payload.details}` : "";
        const message = payload?.message ?? "Request failed.";
        throw new Error(`${message}${validationErrors ? ` ${validationErrors}` : details}`.trim());
    }

    return payload;
}
