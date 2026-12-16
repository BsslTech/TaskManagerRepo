// ─── Helpers ─────────────────────────────────────────────────

function showMessage(text, type) {
    const icons = { success: "success", danger: "error", warning: "warning", info: "info" };
    const titles = { success: "Success", danger: "Error", warning: "Validation", info: "Information" };

    Swal.fire({
        icon: icons[type] || "info",
        title: titles[type] || "Information",
        text: text,
        confirmButtonColor: type === "danger" ? "#dc3545" : "#198754"
    });
}

function getRows() {
    return [...document.getElementById("taskBody").rows];
}

function clearRow(tr) {
    tr.querySelectorAll("input, textarea").forEach(el => el.value = "");
}

// Keeps names like TaskDetails.TaskAssignList[2].StaffId in the correct order
function renumberRows() {
    getRows().forEach((tr, i) => {
        tr.id = "row_" + i;
        tr.cells[0].textContent = i + 1;
        tr.querySelectorAll("[name]").forEach(el => {
            el.name = el.name.replace(/TaskAssignList\[\d+\]/, `TaskAssignList[${i}]`);
        });
        tr.querySelectorAll("[id]").forEach(el => {
            el.id = el.id.replace(/_\d+$/, "_" + i);
        });
    });
}

function addRow() {
    const tbody = document.getElementById("taskBody");
    const newRow = tbody.rows[tbody.rows.length - 1].cloneNode(true);
    clearRow(newRow);
    tbody.appendChild(newRow);
    renumberRows();
}

// ─── Cascading dropdowns (called from onchange in the .cshtml) ──

async function onSystemTypeChange() {
    $(".loadingDiv-parent").fadeIn("fast");
    const systemId = document.getElementById("systemTypeId").value;
    const moduleDropdown = document.getElementById("moduleName");
    const mainMenuDropdown = document.getElementById("mainMenuName");
    const menuDropdown = document.getElementById("menuName");

    moduleDropdown.innerHTML = '<option value="">--Select Module Name--</option>';
    moduleDropdown.disabled = true;
    mainMenuDropdown.innerHTML = '<option value="">--Select Main Menu--</option>';
    mainMenuDropdown.disabled = true;
    menuDropdown.innerHTML = '<option value="">--Select Menu Name--</option>';
    menuDropdown.disabled = true;

    try {
        if (!systemId) return;

        const response = await fetch(`?handler=ModulesBySystem&systemId=${systemId}`);
        if (!response.ok) throw new Error("HTTP " + response.status);

        const modules = await response.json();
        modules.forEach(m => moduleDropdown.add(new Option(m.text, m.value)));
        moduleDropdown.disabled = modules.length === 0;
    } catch (error) {
        console.error("Error fetching modules:", error);
        Swal.fire({ icon: "error", title: "Oops...", text: "Could not load modules. Please try again." });
    } finally {
        $(".loadingDiv-parent").stop(true, true).fadeOut(100);
    }
}

async function onModuleChange() {
    $(".loadingDiv-parent").fadeIn("fast");
    const systemId = document.getElementById("systemTypeId").value;
    const moduleId = document.getElementById("moduleName").value;
    const mainMenuDropdown = document.getElementById("mainMenuName");
    const menuDropdown = document.getElementById("menuName");

    mainMenuDropdown.innerHTML = '<option value="">--Select Main Menu--</option>';
    mainMenuDropdown.disabled = true;
    menuDropdown.innerHTML = '<option value="">--Select Menu Name--</option>';
    menuDropdown.disabled = true;

    try {
        if (!systemId || !moduleId) return;

        const response = await fetch(`?handler=MainMenusByModule&systemId=${systemId}&moduleId=${moduleId}`);
        if (!response.ok) throw new Error("HTTP " + response.status);

        const mainMenus = await response.json();
        mainMenus.forEach(m => mainMenuDropdown.add(new Option(m.text, m.value)));
        mainMenuDropdown.disabled = mainMenus.length === 0;
    } catch (error) {
        console.error("Error fetching main menus:", error);
        Swal.fire({ icon: "error", title: "Oops...", text: "Could not load main menus. Please try again." });
    } finally {
        $(".loadingDiv-parent").stop(true, true).fadeOut(100);
    }
}

async function onMainMenuChange() {
    $(".loadingDiv-parent").fadeIn("fast");
    const mainMenuId = document.getElementById("mainMenuName").value;
    const menuDropdown = document.getElementById("menuName");

    menuDropdown.innerHTML = '<option value="">--Select Menu Name--</option>';
    menuDropdown.disabled = true;

    try {
        if (!mainMenuId) return;

        const response = await fetch(`?handler=MenusByMainMenu&mainMenuId=${mainMenuId}`);
        if (!response.ok) throw new Error("HTTP " + response.status);

        const menus = await response.json();
        menus.forEach(m => menuDropdown.add(new Option(m.text, m.value)));
        menuDropdown.disabled = menus.length === 0;
    } catch (error) {
        console.error("Error fetching menus:", error);
        Swal.fire({ icon: "error", title: "Oops...", text: "Could not load menus. Please try again." });
    } finally {
        $(".loadingDiv-parent").stop(true, true).fadeOut(100);
    }
}

// ─── Save ────────────────────────────────────────────────────

async function saveAssignments() {
    const form = document.getElementById("assignForm");

    const systemId = document.getElementById("systemTypeId").value;
    const moduleId = document.getElementById("moduleName").value;
    const mainMenuId = document.getElementById("mainMenuName").value;
    const menuId = document.getElementById("menuName").value;

    if (!systemId) {
        showMessage("Select system type", "warning");
        return;
    }
    if (!moduleId) {
        showMessage("Select module name", "warning");
        return;
    }
    if (!mainMenuId) {
        showMessage("Select main menu name", "warning");
        return;
    }
    if (!menuId) {
        showMessage("Select menu name", "warning");
        return;
    }

    Swal.fire({
        title: "Saving...",
        allowOutsideClick: false,
        didOpen: () => Swal.showLoading()
    });

    try {
        const response = await fetch("?handler=Save", {
            method: "POST",
            body: new FormData(form)
        });

        const text = await response.text();

        if (!response.ok) {
            Swal.close();
            showMessage(`Save failed (HTTP ${response.status}). ${text.substring(0, 200)}`, "danger");
            return;
        }

        const result = JSON.parse(text);
        Swal.close();
        showMessage(result.statusDescription,
            result.status === "Success" ? "success" : "danger");
    } catch (error) {
        console.error("Save failed:", error);
        Swal.close();
        showMessage("Save failed: " + error.message, "danger");
    }
}

// ─── Refresh: reloads the page and generates a new reference number ──

function refreshPage() {
    window.location.reload();
}

// ─── View Task: loads saved tasks for the selected menu ──────

let savedTasks = [];   // the rows returned by ViewTasks

async function viewTasks() {
    const menuId = document.getElementById("menuName").value;
    if (!menuId) {
        showMessage("Please select a menu first.", "warning");
        return;
    }

    try {
        const response = await fetch(`?handler=ViewTasks&menuId=${encodeURIComponent(menuId)}`);
        if (!response.ok) throw new Error("HTTP " + response.status);

        const tasks = await response.json();
        if (tasks.length === 0) {
            showMessage("No tasks are saved for this menu yet.", "info");
            return;
        }

        renderTaskListModal(tasks);
        bootstrap.Modal.getOrCreateInstance(document.getElementById("taskListModal")).show();
    } catch (error) {
        console.error("View task failed:", error);
        showMessage("Could not load tasks. Check the browser console.", "danger");
    }
}

function renderTaskListModal(tasks) {
    savedTasks = tasks;
    document.getElementById("taskListTitle").textContent = `Saved Tasks (${tasks.length})`;

    const body = document.getElementById("taskListBody");
    body.innerHTML = "";

    tasks.forEach((t, i) => {
        const tr = document.createElement("tr");

        // Select button first, matching the Action header
        const actionTd = document.createElement("td");
        actionTd.style.textAlign = "center";
        const selectBtn = document.createElement("button");
        selectBtn.type = "button";
        selectBtn.className = "btn btn-primary btn-sm task-select-btn";
        selectBtn.textContent = "Select";
        selectBtn.dataset.ref = t.taskReferenceNumber ?? "";
        actionTd.appendChild(selectBtn);
        tr.appendChild(actionTd);

        // Remaining columns in header order
        const values = [
            t.taskReferenceNumber ?? "",
            i + 1,
            t.staffName ?? "",
            t.taskName ?? "",
            (t.startDate || "").substring(0, 10),
            (t.endDate || "").substring(0, 10)
        ];

        values.forEach(v => {
            const td = document.createElement("td");
            td.textContent = v;
            td.style.padding = "8px";
            tr.appendChild(td);
        });

        body.appendChild(tr);
    });
}

// Loads every row saved under one reference number into the form
function loadSavedTask(ref) {
    const group = savedTasks.filter(t => t.taskReferenceNumber === ref);
    if (group.length === 0) return;

    const tbody = document.getElementById("taskBody");
    while (tbody.rows.length < group.length) addRow();
    getRows().forEach(tr => clearRow(tr));

    group.forEach((t, i) => {
        const tr = tbody.rows[i];
        tr.querySelector("input[name$='.StaffId']").value = t.staffId ?? "";
        tr.querySelector("input[id^='staffName_']").value = t.staffName ?? "";
        tr.querySelector("textarea[name$='.TaskName']").value = t.taskName ?? "";
        tr.querySelector("input[name$='.StartDate']").value = (t.startDate || "").substring(0, 10);
        tr.querySelector("input[name$='.EndDate']").value = (t.endDate || "").substring(0, 10);
    });

    // Saving now updates this reference instead of creating a new one
    document.getElementById("taskRefNo").value = ref;

    bootstrap.Modal.getOrCreateInstance(document.getElementById("taskListModal")).hide();
    showMessage(`Loaded ${group.length} task(s) for ${ref}.`, "info");
}

// ─── Date rules, applied per row (works for rows added later) ─

function getToday() {
    const d = new Date();
    const pad = n => String(n).padStart(2, "0");
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
}

function setupDateRules() {
    const today = getToday();
    const tbody = document.getElementById("taskBody");

    getRows().forEach(tr => {
        tr.querySelector("input[name$='.StartDate']").min = today;
        tr.querySelector("input[name$='.EndDate']").min = today;
    });

    // One listener on the tbody covers every row, including cloned ones
    tbody.addEventListener("change", function (e) {
        if (!e.target.name || !e.target.name.endsWith(".StartDate")) return;

        const tr = e.target.closest("tr");
        const end = tr.querySelector("input[name$='.EndDate']");
        end.min = e.target.value || today;

        if (end.value && e.target.value && end.value < e.target.value) {
            end.value = "";
        }
    });
}

// ─── Staff picker (Bootstrap modal) ──────────────────────────

let activeStaffRow = null;   // the table row whose search icon was clicked
let staffCache = null;       // loaded once, then reused

async function loadStaffList() {
    if (staffCache) return staffCache;
    const response = await fetch("?handler=StaffList");
    if (!response.ok) throw new Error("HTTP " + response.status);
    staffCache = await response.json();
    return staffCache;
}

function renderStaffRows(list) {
    const tbody = document.getElementById("staffModalBody");
    tbody.innerHTML = "";

    list.forEach(s => {
        const tr = document.createElement("tr");

        const actionCell = document.createElement("td");
        actionCell.style.textAlign = "center";
        const selectBtn = document.createElement("button");
        selectBtn.type = "button";
        selectBtn.className = "btn btn-primary btn-sm staff-select-btn";
        selectBtn.textContent = "Select";
        selectBtn.dataset.value = s.value;
        selectBtn.dataset.name = s.name;
        actionCell.appendChild(selectBtn);

        const codeCell = document.createElement("td");
        codeCell.textContent = s.code;

        const nameCell = document.createElement("td");
        nameCell.textContent = s.name;

        tr.append(actionCell, codeCell, nameCell);
        tbody.appendChild(tr);
    });
}

function filterStaffRows() {
    const term = document.getElementById("staffSearch").value.trim().toLowerCase();
    const filtered = (staffCache || []).filter(s =>
        String(s.code).toLowerCase().includes(term) ||
        String(s.name).toLowerCase().includes(term));
    renderStaffRows(filtered);
}

async function openStaffPicker(btn) {
    activeStaffRow = btn.closest("tr");
    document.getElementById("staffSearch").value = "";

    try {
        await loadStaffList();
        renderStaffRows(staffCache);
    } catch (error) {
        console.error("Staff list failed:", error);
        showMessage("Could not load staff list.", "danger");
        return;
    }

    const modalEl = document.getElementById("staffModal");
    bootstrap.Modal.getOrCreateInstance(modalEl).show();
    document.getElementById("staffSearch").focus();
}

// ─── Wire up the buttons, the pickers and the date rules ─────

document.addEventListener("DOMContentLoaded", function () {
    document.getElementById("saveBtn").addEventListener("click", saveAssignments);
    document.getElementById("refreshBtn").addEventListener("click", refreshPage);
    document.getElementById("addRowBtn").addEventListener("click", addRow);
    document.getElementById("viewTaskBtn").addEventListener("click", viewTasks);
    setupDateRules();

    // Search icon in any row opens the staff modal
    document.getElementById("taskBody").addEventListener("click", function (e) {
        const btn = e.target.closest(".staff-search-btn");
        if (btn) openStaffPicker(btn);
    });

    // Search box filters the list as you type
    document.getElementById("staffSearch").addEventListener("input", filterStaffRows);

    // Select button fills the row's hidden StaffId and name box, then closes the modal
    document.getElementById("staffModalBody").addEventListener("click", function (e) {
        const btn = e.target.closest(".staff-select-btn");
        if (!btn || !activeStaffRow) return;

        activeStaffRow.querySelector("input[name$='.StaffId']").value = btn.dataset.value;
        activeStaffRow.querySelector("input[id^='staffName_']").value = btn.dataset.name;

        bootstrap.Modal.getOrCreateInstance(document.getElementById("staffModal")).hide();
    });

    // Select button in the saved-task modal loads that save into the form
    document.getElementById("taskListBody").addEventListener("click", function (e) {
        const btn = e.target.closest(".task-select-btn");
        if (btn) loadSavedTask(btn.dataset.ref);
    });
});