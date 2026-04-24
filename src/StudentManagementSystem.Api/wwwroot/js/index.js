document.addEventListener("DOMContentLoaded", () => {
    if (getToken()) {
        window.location.href = "/students.html";
        return;
    }

    const loginForm = document.getElementById("loginForm");

    loginForm.addEventListener("submit", async event => {
        event.preventDefault();
        setStatusMessage("loginStatus", "");

        const payload = {
            username: document.getElementById("username").value.trim(),
            password: document.getElementById("password").value
        };

        try {
            const response = await apiRequest("/api/auth/login", {
                method: "POST",
                body: JSON.stringify(payload)
            });

            setAuth(response.data);
            window.location.href = "/students.html";
        } catch (error) {
            setStatusMessage("loginStatus", error.message);
        }
    });
});
