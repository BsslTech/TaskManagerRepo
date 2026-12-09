let systemSubMenuTable;

// handles the selected system menu (triggered by onchange)
async function SystemMenuChange() {
    try {
        $(".loadingDiv-parent").fadeIn("fast");

        const menuId = document.getElementById('selectSystemMenuElement').value;

        // Store the selected menu ID in the hidden input
        document.getElementById('menuId').value = menuId;

        // If no menu is selected, clear the table
        if (!menuId) {
            // const $table = $('#systemSubMenuSetupTab');

            // if ($.fn.DataTable.isDataTable('#systemSubMenuSetupTab')) {
            //     $table.DataTable().clear().draw();
            // } else {
            //     $('#tableBody').empty();
            // }
            systemSubMenuTable.clear().draw();

            // $(".loadingDiv-parent").fadeOut("slow");
            return;
        }

        // fetches sub menus from the api resource
        const response = await fetch(
            `?handler=SubMenusByMenuId&menuId=${encodeURIComponent(menuId)}`,
            {
                method: 'GET',
                credentials: 'same-origin',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
                }
            }
        );

        if (!response.ok) {
            const text = await response.text();

            // $(".loadingDiv-parent").fadeOut("slow");

            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: `Request failed: ${response.status}, ${text}.`
            });

            return;
        }

        const contentType = response.headers.get('content-type') || '';

        if (contentType.indexOf('application/json') === -1) {
            const text = await response.text();

            // $(".loadingDiv-parent").fadeOut("slow");

            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: `Invalid response: ${text}.`
            });

            return;
        }

        const result = await response.json();

        // Check whether the operation was successful
        if (!result) {
            // $(".loadingDiv-parent").fadeOut("slow");

            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Invalid response from the server."
            });

            return;
        }

        // No submenus found
        if (result.status === 'Failed') {
            // $(".loadingDiv-parent").fadeOut("slow");

            Swal.fire({
                icon: "info",
                title: "Information",
                text: result.statusDescription
            });

            systemSubMenuTable.clear().draw();

            return;
        }

        // Any other unsuccessful response
        if (result.status !== 'Success') {
            // $(".loadingDiv-parent").fadeOut("slow");

            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: result.statusDescription || "Operation failed."
            });

            return;
        }

        // Confirm that the returned data is an array
        if (!Array.isArray(result.statusDescription)) {
            // $(".loadingDiv-parent").fadeOut("slow");

            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "The server returned an unexpected response."
            });

            return;
        }

        const subMenus = result.statusDescription;

        // Build the table rows
        systemSubMenuTable.clear();

        const rows = subMenus.map((item, i) => [
            i + 1,

            `<input type="hidden"
                name="SystemSubMenus[${i}].Id"
                value="${item.id ?? ''}"
                class="subMenuId" />
            <input
                style="width:150px"
                value="${item.code ?? ''}"
                name="SystemSubMenus[${i}].Code"
                onchange="CheckDuplicateCodeValue()"
                type="text"
                class="form-control border-primary subMenuCode" />`,

            `<input
                style="width:450px"
                value="${item.description ?? ''}"
                name="SystemSubMenus[${i}].Description"
                type="text"
                class="form-control border-primary subMenuDescription" />`,

            `<button
                class="btn btn-danger removeRow"
                type="button"
                onclick="DeleteSubMenuSetupRow(this)">
                <i class="fa fa-trash"></i> Delete Row
            </button>`
        ]);

        systemSubMenuTable.rows.add(rows).draw(false);

        systemSubMenuTable.columns.adjust().responsive.recalc();

        // No records returned
        if (subMenus.length === 0) {
            console.log("No submenus found for the selected system menu.");
        }

        // $(".loadingDiv-parent").fadeOut("slow");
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

// checks if previous row fields are empty
let previousRowAlertOpen = false;
// function CheckPreviousSubMenuRow(input) {

//     // Prevent the same alert from opening twice
//     if (previousRowAlertOpen) return;

//     let currentRow = $(input).closest("tr");
//     let isPreviousRowsComplete = true;

//     currentRow.prevAll("tr").get().reverse().forEach(function (row) {

//         let previousCode = $(row).find(".subMenuCode").val().trim();
//         let previousName = $(row).find(".subMenuDescription").val().trim();

//         if (previousCode === "" || previousName === "") {
//             isPreviousRowsComplete = false;
//         }
//     });

//     if (!isPreviousRowsComplete) {

//         previousRowAlertOpen = true;

//         Swal.fire({
//             title: "Error!",
//             text: "Please complete all previous rows before proceeding.",
//             icon: "warning"
//         }).then(() => {

//             // Remove focus from the input after dismissing the alert
//             $(input).blur();

//             previousRowAlertOpen = false;
//         });

//         return false;
//     }

//     return true;
// }
function CheckPreviousSubMenuRow(input) {

    // Stop if an alert is already active
    if (previousRowAlertOpen) {
        return false;
    }

    let currentRow = $(input).closest("tr");
    let isPreviousRowsComplete = true;

    currentRow.prevAll("tr").get().reverse().forEach(function (row) {

        let previousCode = $(row).find(".subMenuCode").val()?.trim() || "";
        let previousName = $(row).find(".subMenuDescription").val()?.trim() || "";

        if (previousCode === "" || previousName === "") {
            isPreviousRowsComplete = false;
        }
    });

    if (!isPreviousRowsComplete) {

        previousRowAlertOpen = true;

        $(input).blur();

        Swal.fire({
            title: "Error!",
            text: "Please complete all previous rows before proceeding.",
            icon: "warning"
        }).then(() => {
            previousRowAlertOpen = false;
        });

        return false;
    }

    return true;
}

// checks for duplicate sub menu codes
function CheckDuplicateCodeValue() {
    let codes = [];
    let hasDuplicate = false;
    let actualDuplicatedCode;

    $(".subMenuCode").each(function () {
        let code = $(this).val().trim().toLowerCase();
        actualDuplicatedCode = $(this).val().trim();

        // We ignoring empty inputs
        if (code === "") return;

        if (codes.includes(code)) {
            hasDuplicate = true;
            return false;
        }

        codes.push(code);
    });

    if (hasDuplicate) {
        Swal.fire({
            title: "Duplicate Code!",
            text: `The Sub Menu Code: ${actualDuplicatedCode} has already been entered. Please use a unique code.`,
            icon: "warning"
        });
        return false;
    }
    return true;
}

// deletes the selected row (dom only)
function DeleteSubMenuSetupRow(button) {

    // the row containing the selected button
    let row = $(button).closest("tr");

    // Remove the selected row through DataTables
    systemSubMenuTable.row(row).remove();

    // Rearrange the S/N values
    let serialNumber = 1;

    systemSubMenuTable.rows({ page: 'all', search: 'none' }).every(function () {

        systemSubMenuTable.cell(this.index(), 0).data(serialNumber);

        serialNumber++;
    });

    // Redraw the table without resetting pagination
    systemSubMenuTable.draw(false);

    // Recalculate table layout
    systemSubMenuTable.columns.adjust().responsive.recalc();
}

// adds empty system sub menu row to the existing table
function AddSystemSubMenuSetup() {

    const selectSystemMenuElement = document.getElementById('selectSystemMenuElement').value;

    if (selectSystemMenuElement.toString().trim().toLowerCase() === '') {
        Swal.fire({
            title: "Warning!",
            text: "Select system menu",
            icon: "warning"
        });
        return;
    }

    let rowCount = systemSubMenuTable.rows().count();

    let newRow = $("#rowTemplate").clone().removeAttr("id");

    newRow.show();

    // set serial number
    newRow.find(".sn").text(rowCount + 1);

    newRow.find("input").each(function () {

        $(this).prop("disabled", false);

        let name = $(this).attr("name");
        if (name)
            $(this).attr("name", name.replace("[0]", `[${rowCount}]`));

        let id = $(this).attr("id");
        if (id)
            $(this).attr("id", id.replace("_0__", `_${rowCount}__`));

        $(this).val("");
    });

    // ADD THROUGH DATATABLE
    systemSubMenuTable.row.add(newRow[0]).draw(false);

    // jump to the page containing the new row
    let pageLength = systemSubMenuTable.page.len();
    let newRowIndex = systemSubMenuTable.rows().count() - 1;
    let newPage = Math.floor(newRowIndex / pageLength);

    systemSubMenuTable.page(newPage).draw(false);

    systemSubMenuTable.columns.adjust().responsive.recalc();
}

// Open System Menu Search Modal
function SearchSystemMenu() {
    document.getElementById('systemMenuSearchInput').value = '';

    const modal = new bootstrap.Modal(
        document.getElementById('systemMenuSearchModal')
    );

    modal.show();

    FilterSystemMenus();
}

function FilterSystemMenus() {
    const searchValue = document.getElementById('systemMenuSearchInput')
        .value.toLowerCase().trim();

    const resultsContainer = document.getElementById('systemMenuSearchResults');
    const menuItems = document.querySelectorAll('.systemMenuSearchItem');

    // if (!searchValue) {
    //     resultsContainer.style.display = 'none';
    //     return;
    // }

    let hasResults = false;
    // let serialNumber = 1;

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
document.getElementById('systemMenuSearchInput')
    .addEventListener('input', FilterSystemMenus);


// Select a System Menu from Search Results
document.addEventListener('click', function (e) {
    const selectedItem = e.target.closest('.systemMenuSearchItem, .selectSystemMenuBtn');

    if (!selectedItem) return;

    const row = selectedItem.closest('.systemMenuSearchItem');

    if (!row) return;

    const menuId = row.dataset.id;

    const selectElement = document.getElementById('selectSystemMenuElement');
    selectElement.value = menuId;

    document.getElementById('menuId').value = menuId;

    bootstrap.Modal.getInstance(
        document.getElementById('systemMenuSearchModal')
    ).hide();

    SystemMenuChange();
});

// focus the cursor on the search input when the modal is shown
$('#systemMenuSearchModal').on('shown.bs.modal', function () {

    setTimeout(function () {
        document.getElementById('systemMenuSearchInput').focus();
    }, 100);
});

// created and initialized data-table
$(document).ready(function () {

    if ($('#systemSubMenuSetupTab').length) {
        systemSubMenuTable = $('#systemSubMenuSetupTab').DataTable({
            responsive: true,
            ordering: false,
            pageLength: 10,
            order: [],
            columnDefs: [
                { orderable: false, targets: 0 }
            ]
        });

        // Validate previous rows when an input receives focus
        $('#systemSubMenuSetupTab')
            .off('focusin.subMenuValidation', '.subMenuCode, .subMenuDescription')
            .on('focusin.subMenuValidation', '.subMenuCode, .subMenuDescription', function () {

                if (!CheckPreviousSubMenuRow(this)) {
                    this.blur();
                }

            });
    }
    const status = document.getElementById('status').value;
    const statusDescription = document.getElementById('statusDescription').value;
    if (status) {
        if (status.toString().trim().toLowerCase() === 'success') {
            Swal.fire({
                title: "Success!",
                text: statusDescription,
                icon: "success"
            });
            return;
        } else {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: statusDescription,
            });
            return;
        }
    }
});

// handle form submission
$(document).on('click', '.btnSubmit', function () {
    const selectSystemMenuElement = $("#selectSystemMenuElement").val();

    if (!selectSystemMenuElement || selectSystemMenuElement.trim() === '') {
        e.preventDefault();

        Swal.fire({
            title: "Warning!",
            text: "Select a system menu",
            icon: "warning"
        });

        return;
    }
    if (!CheckDuplicateCodeValue()) {
        e.preventDefault();
    }

    let valid = true;
    const nodes = systemSubMenuTable.rows().nodes().toArray();

    for (let i = 0; i < nodes.length; i++) {
        const node = nodes[i];
        const subMenuCode = $(node).find('.subMenuCode').val();
        const subMenuDescription = $(node).find('.subMenuDescription').val();

        if (subMenuCode && subMenuCode.toString().trim() !== '') {
            if (!subMenuDescription || subMenuDescription.toString().trim() === '') {
                Swal.fire({
                    icon: "error",
                    title: "Oops...",
                    text: `Sub menu description is required for Sub menu code ${subMenuCode}.`,
                });
                valid = false;
                break;
            }
        }
    }

    if (!valid) return;

    $(".loadingDiv-parent").fadeIn("fast");

    // Render all DataTable rows before submitting the form
    systemSubMenuTable.page.len(-1).draw();

    document.getElementById('postSystemSubMenuForm').click();
});