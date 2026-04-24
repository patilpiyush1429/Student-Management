document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("registerAdminForm");

    function getValidationErrors(password, confirmPassword) {
        const errors = [];
        if (password.length < 8)                        errors.push("At least 8 characters.");
        if (!/[A-Z]/.test(password))                   errors.push("At least one uppercase letter.");
        if (!/[a-z]/.test(password))                   errors.push("At least one lowercase letter.");
        if (!/[0-9]/.test(password))                   errors.push("At least one number.");
        if (!/[^A-Za-z0-9]/.test(password))            errors.push("At least one special character (e.g. @, #, !).");
        if (password !== confirmPassword)               errors.push("Passwords do not match.");
        return errors;
    }

    function showErrors(errors) {
        const list = document.getElementById("registerErrors");
        const status = document.getElementById("registerStatus");
        if (errors.length === 0) {
            list.style.display = "none";
            list.innerHTML = "";
            status.textContent = "";
            return;
        }
        status.textContent = "Please fix the following password errors:";
        status.className = "status-message small mt-3 text-danger";
        list.innerHTML = errors.map(e => `<li>${e}</li>`).join("");
        list.style.display = "block";
    }

    form.addEventListener("submit", async event => {
        event.preventDefault();

        const password = document.getElementById("password").value;
        const confirmPassword = document.getElementById("confirmPassword").value;

        const errors = getValidationErrors(password, confirmPassword);
        if (errors.length > 0) {
            showErrors(errors);
            return;
        }

        showErrors([]);

        const payload = {
            displayName: document.getElementById("displayName").value.trim(),
            userName: document.getElementById("userName").value.trim(),
            email: document.getElementById("email").value.trim(),
            password,
            confirmPassword
        };

        try {
            await apiRequest("/api/auth/register-admin", {
                method: "POST",
                body: JSON.stringify(payload)
            });

            form.reset();
            window.location.replace("/index.html");
        } catch (error) {
            showErrors([]);
            setStatusMessage("registerStatus", error.message);
        }
    });
});
