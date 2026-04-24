document.addEventListener("DOMContentLoaded", async () => {
    if (!requireAuth()) {
        return;
    }

    const form = document.getElementById("studentForm");
    const studentId = new URLSearchParams(window.location.search).get("id");
    const isEditMode = Boolean(studentId);

    document.getElementById("pageTitle").textContent = isEditMode ? "Edit Student" : "Add Student";
    document.getElementById("pageSubtitle").textContent = isEditMode
        ? "Update the selected student record."
        : "Create a new student record.";

    document.getElementById("cancelButton").addEventListener("click", () => {
        window.location.href = "/students.html";
    });

    if (isEditMode) {
        await loadStudent(studentId);
    }

    form.addEventListener("submit", async event => {
        event.preventDefault();
        setStatusMessage("formStatus", "");

        const payload = {
            name: document.getElementById("name").value.trim(),
            email: document.getElementById("email").value.trim(),
            age: Number(document.getElementById("age").value),
            course: document.getElementById("course").value.trim()
        };

        try {
            const url = isEditMode ? `/api/students/${studentId}` : "/api/students";
            const method = isEditMode ? "PUT" : "POST";

            await apiRequest(url, {
                method,
                body: JSON.stringify(payload)
            });

            window.location.href = "/students.html";
        } catch (error) {
            setStatusMessage("formStatus", error.message);
        }
    });
});

async function loadStudent(studentId) {
    try {
        const response = await apiRequest(`/api/students/${studentId}`);
        const student = response.data;

        document.getElementById("name").value = student.name;
        document.getElementById("email").value = student.email;
        document.getElementById("age").value = student.age;
        document.getElementById("course").value = student.course ?? "";
    } catch (error) {
        setStatusMessage("formStatus", error.message);
    }
}
