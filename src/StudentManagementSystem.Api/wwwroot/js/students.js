let currentPageNumber = 1;
let currentPageSize = 10;

document.addEventListener("DOMContentLoaded", async () => {
    if (!requireAuth()) {
        return;
    }

    const user = getCurrentUser();
    if (user) {
        document.getElementById("welcomeUser").textContent = `${user.displayName} (${user.userName})`;
    }

    document.getElementById("logoutButton").addEventListener("click", () => {
        clearAuth();
        window.location.href = "/index.html";
    });

    document.getElementById("refreshButton").addEventListener("click", () => loadStudents());
    document.getElementById("pageSize").addEventListener("change", event => {
        currentPageSize = Number(event.target.value);
        currentPageNumber = 1;
        loadStudents();
    });

    document.getElementById("previousPage").addEventListener("click", () => {
        if (currentPageNumber > 1) {
            currentPageNumber -= 1;
            loadStudents();
        }
    });

    document.getElementById("nextPage").addEventListener("click", () => {
        currentPageNumber += 1;
        loadStudents();
    });

    await loadStudents();
});

async function loadStudents() {
    setStatusMessage("studentsStatus", "");

    try {
        const response = await apiRequest(`/api/students?pageNumber=${currentPageNumber}&pageSize=${currentPageSize}`);
        const result = response.data;

        if (result.totalPages > 0 && currentPageNumber > result.totalPages) {
            currentPageNumber = result.totalPages;
            await loadStudents();
            return;
        }

        if (result.totalPages === 0) {
            currentPageNumber = 1;
        }

        renderStudents(result.items);
        updatePagination(result);
    } catch (error) {
        setStatusMessage("studentsStatus", error.message);
    }
}

function renderStudents(students) {
    const tableBody = document.getElementById("studentsTableBody");
    tableBody.innerHTML = "";

    if (!students || students.length === 0) {
        tableBody.innerHTML = `
            <tr>
                <td colspan="7" class="text-center text-muted py-4">No students found.</td>
            </tr>`;
        return;
    }

    for (const student of students) {
        const row = document.createElement("tr");
        row.innerHTML = `
            <td>${student.id}</td>
            <td>${escapeHtml(student.name)}</td>
            <td>${escapeHtml(student.email)}</td>
            <td>${student.age}</td>
            <td>${escapeHtml(student.course ?? "-")}</td>
            <td>${new Date(student.createdDate).toLocaleString()}</td>
            <td class="text-nowrap">
                <a class="btn btn-sm btn-outline-primary me-2" href="/student-form.html?id=${student.id}">Edit</a>
                <button class="btn btn-sm btn-outline-danger" data-student-id="${student.id}">Delete</button>
            </td>`;

        row.querySelector("button").addEventListener("click", async () => {
            const confirmed = window.confirm(`Delete student ${student.name}?`);
            if (!confirmed) {
                return;
            }

            try {
                await apiRequest(`/api/students/${student.id}`, { method: "DELETE" });
                await loadStudents();
            } catch (error) {
                setStatusMessage("studentsStatus", error.message);
            }
        });

        tableBody.appendChild(row);
    }
}

function updatePagination(result) {
    const totalPages = result.totalPages || 0;
    const pageSummary = totalPages === 0
        ? "No pages available"
        : `Page ${result.pageNumber} of ${totalPages} (${result.totalCount} records)`;

    document.getElementById("pageSummary").textContent = pageSummary;
    document.getElementById("previousPage").disabled = result.pageNumber <= 1;
    document.getElementById("nextPage").disabled = totalPages === 0 || result.pageNumber >= totalPages;

}

function escapeHtml(value) {
    return value
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll("\"", "&quot;")
        .replaceAll("'", "&#39;");
}
