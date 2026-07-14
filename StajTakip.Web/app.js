const API_URL = "http://localhost:8080/api";

let interns = [];
let tasks = [];

const internForm = document.querySelector("#internForm");
const taskForm = document.querySelector("#taskForm");

const internTableBody = document.querySelector("#internTableBody");
const taskTableBody = document.querySelector("#taskTableBody");

const internSelect = document.querySelector("#internId");
const statusFilter = document.querySelector("#statusFilter");
const refreshButton = document.querySelector("#refreshButton");

const internEmpty = document.querySelector("#internEmpty");
const taskEmpty = document.querySelector("#taskEmpty");

const apiStatus = document.querySelector("#apiStatus");
const toast = document.querySelector("#toast");

async function apiRequest(path, options = {}) {
    const response = await fetch(`${API_URL}${path}`, {
        headers: {
            "Content-Type": "application/json",
            ...options.headers
        },
        ...options
    });

    if (!response.ok) {
        let message = `İşlem başarısız oldu. Kod: ${response.status}`;

        try {
            const errorData = await response.json();

            if (errorData.message) {
                message = errorData.message;
            } else if (errorData.title) {
                message = errorData.title;
            }

            if (errorData.errors) {
                message = Object.values(errorData.errors)
                    .flat()
                    .join(" ");
            }
        } catch {
            // Sunucudan JSON hata cevabı gelmediyse varsayılan mesaj kullanılır.
        }

        throw new Error(message);
    }

    if (response.status === 204) {
        return null;
    }

    return response.json();
}

async function loadAllData() {
    setApiStatus("loading", "API kontrol ediliyor");

    try {
        await Promise.all([
            loadInterns(),
            loadTasks()
        ]);

        setApiStatus("online", "API bağlantısı aktif");
        updateStatistics();
    } catch (error) {
        setApiStatus("offline", "API bağlantısı kurulamadı");
        showToast(error.message, "error");
    }
}

async function loadInterns() {
    interns = await apiRequest("/interns");

    renderInterns();
    renderInternOptions();
}

async function loadTasks() {
    tasks = await apiRequest("/workitems");
    renderTasks();
}

function renderInterns() {
    internTableBody.innerHTML = "";

    internEmpty.style.display =
        interns.length === 0 ? "block" : "none";

    document.querySelector("#internCount").textContent =
        `${interns.length} kayıt`;

    interns.forEach((intern) => {
        const row = document.createElement("tr");

        row.innerHTML = `
            <td>${intern.id}</td>

            <td>
                <strong>${escapeHtml(intern.fullName)}</strong>
            </td>

            <td>${escapeHtml(intern.email)}</td>

            <td>${escapeHtml(intern.department)}</td>

            <td>${formatDate(intern.startDate)}</td>

            <td>
                <button
                    class="button danger"
                    data-delete-intern="${intern.id}"
                    type="button"
                >
                    Sil
                </button>
            </td>
        `;

        internTableBody.appendChild(row);
    });
}

function renderInternOptions() {
    const selectedValue = internSelect.value;

    internSelect.innerHTML = `
        <option value="">Stajyer seçin</option>
    `;

    interns.forEach((intern) => {
        const option = document.createElement("option");

        option.value = intern.id;
        option.textContent =
            `${intern.fullName} - ${intern.department}`;

        internSelect.appendChild(option);
    });

    if (
        selectedValue &&
        interns.some((intern) => String(intern.id) === selectedValue)
    ) {
        internSelect.value = selectedValue;
    }

    internSelect.disabled = interns.length === 0;
}

function renderTasks() {
    const selectedStatus = statusFilter.value;

    const filteredTasks = selectedStatus
        ? tasks.filter((task) => task.status === selectedStatus)
        : tasks;

    taskTableBody.innerHTML = "";

    taskEmpty.style.display =
        filteredTasks.length === 0 ? "block" : "none";

    document.querySelector("#taskCount").textContent =
        `${filteredTasks.length} görev`;

    filteredTasks.forEach((task) => {
        const row = document.createElement("tr");

        row.innerHTML = `
            <td>${task.id}</td>

            <td>
                <span class="task-title">
                    ${escapeHtml(task.title)}
                </span>

                <span class="task-description">
                    ${escapeHtml(task.description || "Açıklama bulunmuyor")}
                </span>
            </td>

            <td>${escapeHtml(task.internName)}</td>

            <td>${formatDate(task.dueDate)}</td>

            <td>
                <select
                    class="status-select"
                    data-task-status="${task.id}"
                >
                    ${createStatusOptions(task.status)}
                </select>
            </td>

            <td>
                <button
                    class="button danger"
                    data-delete-task="${task.id}"
                    type="button"
                >
                    Sil
                </button>
            </td>
        `;

        taskTableBody.appendChild(row);
    });
}

function createStatusOptions(currentStatus) {
    const statuses = [
        ["Pending", "Bekliyor"],
        ["InProgress", "Devam ediyor"],
        ["Completed", "Tamamlandı"],
        ["Cancelled", "İptal edildi"]
    ];

    return statuses
        .map(([value, label]) => `
            <option
                value="${value}"
                ${value === currentStatus ? "selected" : ""}
            >
                ${label}
            </option>
        `)
        .join("");
}

function updateStatistics() {
    document.querySelector("#totalInterns").textContent =
        interns.length;

    document.querySelector("#totalTasks").textContent =
        tasks.length;

    document.querySelector("#inProgressTasks").textContent =
        tasks.filter((task) =>
            task.status === "InProgress"
        ).length;

    document.querySelector("#completedTasks").textContent =
        tasks.filter((task) =>
            task.status === "Completed"
        ).length;
}

internForm.addEventListener("submit", async (event) => {
    event.preventDefault();

    const internData = {
        fullName: document.querySelector("#fullName").value.trim(),
        email: document.querySelector("#email").value.trim(),
        department: document.querySelector("#department").value.trim()
    };

    try {
        await apiRequest("/interns", {
            method: "POST",
            body: JSON.stringify(internData)
        });

        internForm.reset();

        await loadInterns();
        updateStatistics();

        showToast("Stajyer başarıyla kaydedildi.", "success");
    } catch (error) {
        showToast(error.message, "error");
    }
});

taskForm.addEventListener("submit", async (event) => {
    event.preventDefault();

    const dueDate = document.querySelector("#dueDate").value;

    const taskData = {
        title: document.querySelector("#taskTitle").value.trim(),

        description:
            document.querySelector("#taskDescription").value.trim(),

        dueDate: dueDate
            ? `${dueDate}T17:00:00Z`
            : null,

        internId: Number(internSelect.value)
    };

    try {
        await apiRequest("/workitems", {
            method: "POST",
            body: JSON.stringify(taskData)
        });

        taskForm.reset();

        await loadTasks();
        updateStatistics();

        showToast("Görev başarıyla oluşturuldu.", "success");
    } catch (error) {
        showToast(error.message, "error");
    }
});

internTableBody.addEventListener("click", async (event) => {
    const button = event.target.closest("[data-delete-intern]");

    if (!button) {
        return;
    }

    const internId = Number(button.dataset.deleteIntern);

    const intern = interns.find((item) => item.id === internId);

    const confirmed = confirm(
        `${intern?.fullName || "Bu stajyer"} silinsin mi? ` +
        "Stajyere ait görevler de silinebilir."
    );

    if (!confirmed) {
        return;
    }

    try {
        await apiRequest(`/interns/${internId}`, {
            method: "DELETE"
        });

        await Promise.all([
            loadInterns(),
            loadTasks()
        ]);

        updateStatistics();

        showToast("Stajyer silindi.", "success");
    } catch (error) {
        showToast(error.message, "error");
    }
});

taskTableBody.addEventListener("change", async (event) => {
    const select = event.target.closest("[data-task-status]");

    if (!select) {
        return;
    }

    const taskId = Number(select.dataset.taskStatus);

    try {
        await apiRequest(`/workitems/${taskId}/status`, {
            method: "PATCH",
            body: JSON.stringify({
                status: select.value
            })
        });

        await loadTasks();
        updateStatistics();

        showToast("Görev durumu güncellendi.", "success");
    } catch (error) {
        showToast(error.message, "error");
        await loadTasks();
    }
});

taskTableBody.addEventListener("click", async (event) => {
    const button = event.target.closest("[data-delete-task]");

    if (!button) {
        return;
    }

    const taskId = Number(button.dataset.deleteTask);

    const confirmed = confirm("Bu görev kalıcı olarak silinsin mi?");

    if (!confirmed) {
        return;
    }

    try {
        await apiRequest(`/workitems/${taskId}`, {
            method: "DELETE"
        });

        await loadTasks();
        updateStatistics();

        showToast("Görev silindi.", "success");
    } catch (error) {
        showToast(error.message, "error");
    }
});

statusFilter.addEventListener("change", renderTasks);

refreshButton.addEventListener("click", loadAllData);

function formatDate(dateValue) {
    if (!dateValue) {
        return "Belirtilmedi";
    }

    const date = new Date(dateValue);

    if (Number.isNaN(date.getTime())) {
        return "Geçersiz tarih";
    }

    return new Intl.DateTimeFormat("tr-TR", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric"
    }).format(date);
}

function setApiStatus(status, message) {
    apiStatus.className = `api-status ${status}`;

    apiStatus.innerHTML = `
        <span class="status-dot"></span>
        ${message}
    `;
}

function showToast(message, type = "success") {
    toast.textContent = message;
    toast.className = `toast ${type} show`;

    window.clearTimeout(showToast.timeout);

    showToast.timeout = window.setTimeout(() => {
        toast.classList.remove("show");
    }, 3500);
}

function escapeHtml(value) {
    const replacements = {
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#039;"
    };

    return String(value).replace(
        /[&<>"']/g,
        (character) => replacements[character]
    );
}

loadAllData();