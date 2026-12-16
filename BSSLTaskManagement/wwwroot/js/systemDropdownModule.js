let systemDropdownSubMenuTable;

// Function to load the System Dropdown Sub-Menu items into the DataTable
async function SystemDropdownMenuChange() {
    try {
        $(".loadingDiv-parent").fadeIn("fast");

        const menuId = document.getElementById('selectSysDrpdwnMenu').value;

        const subMenuDropdown = document.getElementById('selectSysDrpdwnSubMenu');
        const subMenuSearchButton = document.getElementById('searchSubSystemMenuBtn');

        // Enable or disable the submenu dropdown and search button based on menu selection
        subMenuDropdown.disabled = !menuId;
        subMenuSearchButton.disabled = !menuId;

        subMenuDropdown.innerHTML = `
            <option value="">--Select System Sub-Menu--</option>
        `;

        systemDropdownSubMenuTable.clear().draw();

        $("#systemDropdownTableContainer").hide();
        
        // If no menu is selected, clear and hide the table
        if (!menuId) {
            console.log("No menu selected, clearing submenu dropdown and hiding table");
            return;
        }

        // Reset the submenu dropdown
        subMenuDropdown.innerHTML = `
            <option value="">--Select System Sub-Menu--</option>
        `;

        if (!menuId) {
            $(".loadingDiv-parent").fadeOut("slow");
            return;
        }

        const response = await fetch(
            `?handler=SubMenusByMenuId&menuId=${encodeURIComponent(menuId)}`,
            {
                method: 'GET',
                credentials: 'same-origin',
                headers: {
                    'Content-Type': 'application/json'
                }
            }
        );

        if (!response.ok) {
            throw new Error(`Request failed: ${response.status}`);
        }

        const result = await response.json();

        if (result.status !== 'Success') {
            Swal.fire({
                icon: result.status === 'info' ? "info" : "error",
                title: result.status === 'info' ? "Information" : "Oops...",
                text: result.status !== 'info' ? result.statusDescription :
                        "No sub menu found for the selected system menu, please create one and try again."
            });
            return;
        }

        // Populate the submenu dropdown
        result.data.forEach(item => {
            const option = document.createElement('option');

            option.value = item.id;
            option.textContent = item.description;

            subMenuDropdown.appendChild(option);
        });

        subMenuDropdown.disabled = false;
        subMenuSearchButton.disabled = false;

        // Populate the Sub System Menu search modal
        PopulateSubSystemMenuSearchResults(result.data);
    }
    catch (e) {
        console.log(e);

        // $(".loadingDiv-parent").fadeOut("slow");

        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "An error occurred while loading the submenus."
        });
    } finally {
        $(".loadingDiv-parent").stop(true, true).fadeOut(100);
    }
}

// Function to load the System Dropdown Sub-Menu items into the DataTable
async function SystemDropdownSubMenuChange() {
    try {
        $(".loadingDiv-parent").fadeIn("fast");

        const menuId = document.getElementById('selectSysDrpdwnMenu').value;
        const subMenuId = document.getElementById('selectSysDrpdwnSubMenu').value;

        // If no submenu is selected, clear and hide the table
        if (!subMenuId) {
            systemDropdownSubMenuTable.clear().draw();

            $("#systemDropdownTableContainer").hide();

            return;
        }

        const response = await fetch(`?handler=SubMenuByMenuId&menuId=${encodeURIComponent(menuId)}&subMenuId=${encodeURIComponent(subMenuId)}`);

        if (!response.ok) {
            // console.log(`Request failed: ${response.status}`);
            const text = await response.text();

            // $(".loadingDiv-parent").fadeOut("slow");

            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: `Request failed: ${response.status}, ${text}.`
            });

            return;
        }

        const result = await response.json();

        // Clear existing rows
        systemDropdownSubMenuTable.clear();

        // If no records exist, generate 5 default rows
        if (!result.data || result.data.length === 0) {
            result.data = Array.from({ length: 5 }, () => ({
                code: '',
                systemDescription: '',
                description: '',
                orderNumber: '',
                relatedTo: ''
            }));
        }

        // Create the new rows
        const rows = result.data.map((item, i) => {
            return [
                i + 1,

                `<input
                    style="width:100px"
                    onchange="CheckForDuplicateCodes()"
                    
                    value="${item.code ?? ''}"
                    type="text"
                    required
                    class="form-control border-primary dropdownCode" />`,

                `<input
                    style="width:250px"
                    
                    value="${item.systemDescription ?? ''}"
                    type="text"
                    required
                    class="form-control border-primary dropdownName" />`,
                `<input
                    style="width:350px"
                    value="${item.description ?? ''}"
                    type="text"
                    class="form-control border-primary description" />`,
                `<input
                    style="width:100px"
                    onchange="CheckForDuplicateOrderNumber()"
                    value="${item.orderNumber ?? ''}"
                    type="text"
                    required
                    class="form-control border-primary orderNumber" />`,

                `<select
                    style="width:150px"
                    class="form-control form-select border-primary relatedTo">

                    <option value="">--Select--</option>
                    

                </select>`,

                `<button
                    class="btn btn-danger removeRow"
                    type="button"
                    onclick="DeleteDropdownSubMenuRow(this)">

                    <i class="fa fa-trash"></i>
                </button>`
            ];
        });

        // Add the retrieved records
        systemDropdownSubMenuTable.rows.add(rows).draw();

        $("#systemDropdownTableContainer").show();

        // Recalculate column widths after displaying the hidden table
        systemDropdownSubMenuTable.columns.adjust().draw(false);

    }
    catch (error) {
        console.error("Error loading dropdown items:", error);

        systemDropdownSubMenuTable.clear().draw();
        $("#systemDropdownTableContainer").hide();

        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "An error occurred while loading dropdown items."
        });
    }
    finally {
        $(".loadingDiv-parent").fadeOut("fast");
    }
}

// Function to add a new row to the DataTable
function AddDropdownSubMenuRow() {

    const rowNumber = systemDropdownSubMenuTable.rows().count() + 1;

    const newRow = [
        rowNumber,

        `<input
            style="width:100px"
            type="text"
            required
            onchange="CheckForDuplicateCodes()"
            
            class="form-control border-primary dropdownCode" />`,

        `<input
            style="width:250px"
            type="text"
            required
            
            class="form-control border-primary dropdownName" />`,

        `<input
            style="width:350px"
            type="text"
            class="form-control border-primary description" />`,

        `<input
            style="width:100px"
            type="text"
            required
            onchange="CheckForDuplicateOrderNumber()"
            class="form-control border-primary orderNumber" />`,

        `<select
            style="width:150px"
            class="form-control form-select border-primary relatedTo">
            <option value="">--Select--</option>
        </select>`,

        `<button
            class="btn btn-danger removeRow"
            type="button"
            onclick="DeleteDropdownSubMenuRow(this)">
            <i class="fa fa-trash"></i>
        </button>`
    ];

    systemDropdownSubMenuTable.row.add(newRow).draw(false);

    $("#systemDropdownTableContainer").show();

    systemDropdownSubMenuTable.columns.adjust().draw(false);
}

// Function to submit System Dropdown Sub-Menu records
async function SubmitDropdownSubMenu() {
    try {

        if (CheckForDuplicateCodes() || CheckForDuplicateOrderNumber()) {
            return;
        }

        $(".loadingDiv-parent").fadeIn("fast");

        const menuId = document.getElementById('selectSysDrpdwnMenu').value;
        const subMenuId = document.getElementById('selectSysDrpdwnSubMenu').value;

        // Ensure a menu and submenu have been selected.
        if (!menuId || !subMenuId) {

            Swal.fire({
                icon: "warning",
                title: "Missing Selection",
                text: "Please select a System Menu and System Sub-Menu."
            });

            return;
        }

        // Get all DataTable rows, including rows on other pages.
        const tableRows = systemDropdownSubMenuTable.rows().nodes().toArray();

        if (tableRows.length === 0) {

            Swal.fire({
                icon: "warning",
                title: "No Records",
                text: "Please add at least one dropdown record."
            });

            return;
        }

        const systemDropdownSubMenu = [];

        // Validate and collect the rows.
        for (let i = 0; i < tableRows.length; i++) {

            const row = $(tableRows[i]);

            const codeInput = row.find('.dropdownCode')[0];
            const nameInput = row.find('.dropdownName')[0];
            const descriptionInput = row.find('.description')[0];
            const orderNumberInput = row.find('.orderNumber')[0];
            const relatedToInput = row.find('.relatedTo')[0];

            // Get trimmed values
            const code = codeInput?.value.trim() || "";
            const name = nameInput?.value.trim() || "";
            const description = descriptionInput?.value.trim() || "";
            const orderNumberValue = orderNumberInput?.value.trim() || "";
            const relatedTo = relatedToInput?.value || "";

            // Skip completely empty/default rows
            if (!code && !name && !orderNumberValue) {
                continue;
            }

            // Validate required fields
            const requiredInputs = [
                codeInput,
                nameInput,
                orderNumberInput
            ];

            for (const input of requiredInputs) {

                if (!input || !input.value.trim()) {

                    if (input) {
                        input.reportValidity();
                    }
                    else {
                        Swal.fire({
                            icon: "error",
                            title: "Invalid Row",
                            text: `A required field is missing in row ${i + 1}.`
                        });
                    }

                    return;
                }
            }

            // Validate Order Number as a number
            const orderNumber = Number(orderNumberValue);

            if (!Number.isInteger(orderNumber) || orderNumber < 1) {

                orderNumberInput.setCustomValidity("Enter a valid positive whole number (1 or greater).");
                orderNumberInput.reportValidity();
                orderNumberInput.setCustomValidity("");

                return;
            }

            // Add only valid, completed records
            systemDropdownSubMenu.push({

                code: code,

                systemDescription: name,

                description: description,

                orderNumber: orderNumber,

                relatedTo: relatedTo

            });
        }

        // Ensure at least one valid record exists
        if (systemDropdownSubMenu.length === 0) {

            Swal.fire({
                icon: "warning",
                title: "No Records",
                text: "Please complete at least one dropdown record before submitting."
            });

            return;
        }

        // Check duplicate codes before sending.
        const codes = systemDropdownSubMenu.map(
            item => item.code.toLowerCase()
        );

        if (new Set(codes).size !== codes.length) {

            Swal.fire({
                icon: "warning",
                title: "Duplicate Codes",
                text: "Each dropdown record must have a unique code within the selected Sub-Menu."
            });

            return;
        }

        // Prepare form data for Razor Pages model binding.
        const formData = new URLSearchParams();

        formData.append("menuId", menuId);
        formData.append("subMenuId", subMenuId);

        systemDropdownSubMenu.forEach((item, i) => {

            formData.append(
                `systemDropdownSubMenu[${i}].Code`,
                item.code
            );

            formData.append(
                `systemDropdownSubMenu[${i}].SystemDescription`,
                item.systemDescription
            );

            formData.append(
                `systemDropdownSubMenu[${i}].Description`,
                item.description
            );

            formData.append(
                `systemDropdownSubMenu[${i}].OrderNumber`,
                item.orderNumber
            );

            formData.append(
                `systemDropdownSubMenu[${i}].RelatedTo`,
                item.relatedTo
            );

        });

        // Retrieve the Razor Pages antiforgery token.
        const token = document.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        if (!token) {
            throw new Error("Antiforgery token not found.");
        }

        const response = await fetch(
            `?handler=SubMenuByMenuId`,
            {
                method: "POST",

                credentials: "same-origin",

                headers: {
                    "Content-Type": "application/x-www-form-urlencoded",
                    "RequestVerificationToken": token
                },

                body: formData.toString()
            }
        );

        if (!response.ok) {
            throw new Error(`Request failed: ${response.status}`);
        }

        const result = await response.json();

        if (result.status?.toLowerCase() === "success") {

                Swal.fire({
                icon: "success",
                title: "Successful",
                text: result.statusDescription
            });

            // // Reload the saved records.
            // await SystemDropdownSubMenuChange();
            // Reset System Menu
            document.getElementById('selectSysDrpdwnMenu').value = "";

            // Reset Sub-Menu
            document.getElementById('selectSysDrpdwnSubMenu').innerHTML = `
                <option value="">--Select System Sub-Menu--</option>
            `;

            // Reset hidden IDs
            document.getElementById('menuId').value = "";
            document.getElementById('subMenuId').value = "";

            // Clear the DataTable
            systemDropdownSubMenuTable.clear().draw();

            // Hide the table container
            $("#systemDropdownTableContainer").hide();
        }
        else {

            console.error("Failed to save dropdown records:", result.statusDescription);
            Swal.fire({
                icon: "error",
                title: "Unable to Save",
                text: result.statusDescription || "An error occurred while saving the records."
            });

        }

    }
    catch (error) {

        console.error("Error submitting dropdown records:", error);

        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "An error occurred while submitting dropdown records."
        });

    }
    finally {
        // window.location.reload();
        $(".loadingDiv-parent").stop(true, true).fadeOut(100);
    }
}

function CheckForDuplicateCodes() {
    const tableRows = systemDropdownSubMenuTable.rows().nodes().toArray();

    const codes = tableRows.map(row => {
        const codeInput = $(row).find('.dropdownCode')[0];
        return codeInput ? codeInput.value.trim().toLowerCase() : null;
    }).filter(code => code !== null && code !== "");

    // No need to check if there is only one non-empty code
    if (codes.length <= 1) {
        return false;
    }

    const duplicates = codes.filter(
        (code, index) => codes.indexOf(code) !== index
    );

    if (duplicates.length > 0) {
        Swal.fire({
            icon: "warning",
            title: "Duplicate Codes",
            text: `Duplicate code found: ${[...new Set(duplicates)].join(", ")}. Each dropdown record must have a unique code.`
        });

        return true;
    }

    return false;
}

function CheckForDuplicateOrderNumber() {
    const tableRows = systemDropdownSubMenuTable.rows().nodes().toArray();

    const orderNumber = tableRows.map(row => {
        const orderNumberInput = $(row).find('.orderNumber')[0];
        return orderNumberInput ? orderNumberInput.value.trim().toLowerCase() : null;
    }).filter(orderNumber => orderNumber !== null && orderNumber !== "");

    // No need to check if there is only one non-empty code
    if (orderNumber.length <= 1) {
        return false;
    }

    const duplicates = orderNumber.filter(
        (value, index) => orderNumber.indexOf(value) !== index
    );

    if (duplicates.length > 0) {
        Swal.fire({
            icon: "warning",
            title: "Duplicate Order Numbers",
            text: `Duplicate order number found. Each record must be unique.`
        });

        return true;
    }

    return false;
}

let previousRowAlertOpen = false;

function CheckPreviousRowForEmpty(input) {

    // Prevent multiple alerts from opening
    if (previousRowAlertOpen) {
        return false;
    }

    const currentRow = $(input).closest('tr');
    const previousRows = currentRow.prevAll('tr');

    let errorMessage = "";

    previousRows.each(function () {

        const previousCodeInput = $(this).find('.dropdownCode')[0];
        const previousNameInput = $(this).find('.dropdownName')[0];
        const previousOrderNumberInput = $(this).find('.orderNumber')[0];

        if (previousCodeInput && !previousCodeInput.value.trim()) {
            errorMessage = "Please fill in the code for all previous rows before adding a new one.";
            return false;
        }

        if (previousNameInput && !previousNameInput.value.trim()) {
            errorMessage = "Please fill in the name for all previous rows before adding a new one.";
            return false;
        }

        if (previousOrderNumberInput && !previousOrderNumberInput.value.trim()) {
            errorMessage = "Please fill in the order number for all previous rows before adding a new one.";
            return false;
        }

    });

    if (errorMessage !== "") {

        previousRowAlertOpen = true;

        Swal.fire({
            icon: "warning",
            title: "Incomplete Previous Row",
            text: errorMessage,
            returnFocus: false
        }).then(() => {
            previousRowAlertOpen = false;
        });

        return false;
    }

    return true;
}

// function to delete a row from the DataTable
function DeleteDropdownSubMenuRow(button) {
    systemDropdownSubMenuTable
        .row($(button).closest('tr'))
        .remove()
        .draw();
}

// modal search for system menus start
// Open System Menu Search Modal
function SearchSystemMenu() {
    document.getElementById('systemMenuDropDownSearchInput').value = '';

    const modal = new bootstrap.Modal(
        document.getElementById('systemMenuDropdownSearchModal')
    );

    modal.show();

    FilterSystemMenus();
}
function FilterSystemMenus() {
    const searchValue = document.getElementById('systemMenuDropDownSearchInput')
        .value.toLowerCase().trim();

    const resultsContainer = document.getElementById('systemMenuDropdownSearchResults');
    const menuItems = document.querySelectorAll('.systemMenuDropdownSearchItem');

    // if (!searchValue) {
    //     resultsContainer.style.display = 'none';
    //     return;
    // }

    let hasResults = false;
    // let serialNumber = 1;
    // console.log("menuItems:")
    // console.table(menuItems)

    menuItems.forEach(item => {
        const menuCode = item.cells[1].textContent.toLowerCase();
        const menuName = item.cells[2].textContent.toLowerCase();

        const matches = menuCode.includes(searchValue) ||
                        menuName.includes(searchValue);

        item.style.display = matches ? '' : 'none';

        if (matches) {
            // item.cells[0].textContent = serialNumber++;
            hasResults = true;
        }
    });

    resultsContainer.style.display = hasResults ? 'block' : 'none';
}

// Search as user types
document.getElementById('systemMenuDropDownSearchInput')
    .addEventListener('input', FilterSystemMenus);


// Select a System Menu from Search Results
document.addEventListener('click', function (e) {
    const selectedItem = e.target.closest('.systemMenuDropdownSearchItem, .selectSystemMenuDropdownBtn');

    if (!selectedItem) return;

    const row = selectedItem.closest('.systemMenuDropdownSearchItem');

    if (!row) return;

    const menuId = row.dataset.id;

    const selectElement = document.getElementById('selectSysDrpdwnMenu');
    selectElement.value = menuId;

    document.getElementById('menuId').value = menuId;

    bootstrap.Modal.getInstance(
        document.getElementById('systemMenuDropdownSearchModal')
    ).hide();

    SystemDropdownMenuChange();
});

// focus the cursor on the search input when the modal is shown
$('#systemMenuDropdownSearchModal').on('shown.bs.modal', function () {

    setTimeout(function () {
        document.getElementById('systemMenuDropDownSearchInput').focus();
    }, 100);
});
// modal search for system menus end

// modal search for sub system menus start
// Open Sub System Menu Search Modal
function SearchSubSystemMenu() {
    document.getElementById('subSystemMenuDropDownSearchInput').value = '';

    const modal = new bootstrap.Modal(
        document.getElementById('subSystemMenuDropdownSearchModal')
    );

    modal.show();

    FilterSubSystemMenus();
}
function PopulateSubSystemMenuSearchResults(subMenus) {
    const tableBody = document.getElementById('subSystemMenuDropdownSearchTableBody');

    // Clear previous submenu search results
    tableBody.innerHTML = '';

    subMenus.forEach(item => {
        const row = document.createElement('tr');

        row.className = 'subSystemMenuDropdownSearchItem';
        row.dataset.id = item.id;
        row.style.cursor = 'pointer';

        row.innerHTML = `
            <td>
                <button type="button"
                    class="btn btn-primary btn-sm subSelectSystemMenuDropdownBtn">
                    Select
                </button>
            </td>
            <td></td>
            <td></td>
        `;

        // Populate text safely
        row.cells[1].textContent = item.code ?? '';
        row.cells[2].textContent = item.description ?? '';

        tableBody.appendChild(row);
    });

    // Display all retrieved records initially
    FilterSubSystemMenus();
}
function FilterSubSystemMenus() {
    const searchValue = document.getElementById('subSystemMenuDropDownSearchInput')
        .value.toLowerCase().trim();

    const resultsContainer = document.getElementById('subSystemMenuDropdownSearchResults');
    const subMenuItems = document.querySelectorAll('.subSystemMenuDropdownSearchItem');

    // if (!searchValue) {
    //     resultsContainer.style.display = 'none';
    //     return;
    // }

    let hasResults = false;
    // let serialNumber = 1;
    // console.log("subMenuItems:")
    // console.table(subMenuItems)

    subMenuItems.forEach(item => {
        const menuCode = item.cells[1].textContent.toLowerCase();
        const menuName = item.cells[2].textContent.toLowerCase();

        const matches = menuCode.includes(searchValue) ||
                        menuName.includes(searchValue);

        item.style.display = matches ? '' : 'none';

        if (matches) {
            // item.cells[0].textContent = serialNumber++;
            hasResults = true;
        }
    });

    resultsContainer.style.display = hasResults ? 'block' : 'none';
}

// Search as user types
document.getElementById('subSystemMenuDropDownSearchInput')
    .addEventListener('input', FilterSubSystemMenus);


// Select a System Menu from Search Results
document.addEventListener('click', function (e) {
    const selectedItem = e.target.closest('.subSystemMenuDropdownSearchItem, .subSelectSystemMenuDropdownBtn');

    if (!selectedItem) return;

    const row = selectedItem.closest('.subSystemMenuDropdownSearchItem');

    if (!row) return;

    const subMenuId = row.dataset.id;

    const selectElement = document.getElementById('selectSysDrpdwnSubMenu');
    selectElement.value = subMenuId;

    document.getElementById('subMenuId').value = subMenuId;

    bootstrap.Modal.getInstance(
        document.getElementById('subSystemMenuDropdownSearchModal')
    ).hide();

    SystemDropdownSubMenuChange();
});

// focus the cursor on the search input when the modal is shown
$('#subSystemMenuDropdownSearchModal').on('shown.bs.modal', function () {

    setTimeout(function () {
        document.getElementById('subSystemMenuDropDownSearchInput').focus();
    }, 100);
});
// modal search for sub system menus end

// create and initialize the DataTable when the document is ready
$(document).ready(function () {

    if ($('#systemDropdownSubMenuTab').length) {
        systemDropdownSubMenuTable = $('#systemDropdownSubMenuTab').DataTable({
            responsive: true,
            ordering: false,
            pageLength: 10,
            order: [],

            // Set the DOM structure to only show the table and pagination controls
            dom: 't',

            columnDefs: [
                { orderable: false, targets: 0 }
            ]
        });

        // Validate previous rows when a user focuses an input,
        // whether by clicking or using the Tab key.
        $('#systemDropdownSubMenuTab')
            .off('focusin.dropdownValidation', '.dropdownCode, .dropdownName, .orderNumber')
            .on('focusin.dropdownValidation', '.dropdownCode, .dropdownName, .orderNumber', function () {

                if (!CheckPreviousRowForEmpty(this)) {
                    this.blur();
                }

            });
    }

});