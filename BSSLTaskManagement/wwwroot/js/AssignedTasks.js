async function OpenTaskModal(taskReferenceNumber) {

    $(".loadingDiv-parent").fadeIn("fast");

    // Display modal
    const modalElement = document.getElementById('assignedTasksModal');

    const assignedTasksModal =
        bootstrap.Modal.getOrCreateInstance(modalElement);

    const acceptTask = document.getElementById("acceptTask");
    const completed = document.getElementById("completed");

    if (!taskReferenceNumber){
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "Can't open this task details"
        });
        assignedTasksModal.hide();
        return;
    }

    try {
        // let result = await modalResponse.json();
        const assignedTasks = JSON.parse(
            document.getElementById('assignedTasksData').textContent
        );

        const result = assignedTasks.find(
            task => task.TaskReferenceNumber === taskReferenceNumber
        );

        if (!result) {
            Swal.fire({
                icon: "error",
                title: "Oops...",
                text: "Task details not found."
            });

            assignedTasksModal.hide();
            return;
        }
        
        // Populate task details
        document.getElementById('taskReferenceNumber').value = result.TaskReferenceNumber ?? "";

        document.getElementById('systemType').value = result.SystemType ?? "";

        document.getElementById('moduleSetup').value = result.ModuleSetup ?? "";

        document.getElementById('mainMenu').value = result.MainMenu ?? "";

        document.getElementById('menuName').value = result.MenuName ?? "";

        document.getElementById('taskDescription').value = result.TaskDescription ?? "";

        // Populate dates
        document.getElementById('startDate').value =
            result.StartDate ? result.StartDate.substring(0, 10) : "";

        document.getElementById('endDate').value =
            result.EndDate ? result.EndDate.substring(0, 10) : "";

        // Populate accepted status
        if (result.AcceptTask) {
            acceptTask.value = "true";
            acceptTask.disabled = true;
        } else {
            acceptTask.value = "";
            acceptTask.disabled = false;
        }

        // Populate completed status
        document.getElementById('completed').value = (result.Completed && result.Completed) ? "completed":
                                                        (result.AcceptTask) ? "on-going" : "";
        if (result.AcceptTask && !result.Completed) {
            completed.disabled = false;
        } else {
            completed.disabled = true;
        }

        // Populate comment
        document.getElementById('commentObservation').value =
            result.CommentObservation ?? "";

        assignedTasksModal.show();
    } catch (e) {
        console.log(e);
        // $(".loadingDiv-parent").fadeOut("slow");

        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "An error occurred while loading the task."
        });
        assignedTasksModal.hide();
    } finally {
        $(".loadingDiv-parent").stop(true, true).fadeOut(100);
    }
}

async function UpdateTask() {
    const acceptTask = document.getElementById("acceptTask");
    const acceptanceStatus = acceptTask.value;
    const completedStatus = document.getElementById("completed").value;
    if (acceptanceStatus === null || acceptanceStatus === "") {
        Swal.fire({
            icon: "error",
            title: "Not allowed",
            text: "You must accept the task to proceed"
        });
        return;
    }

    $(".loadingDiv-parent").fadeIn("fast");

    // Display modal
    const modalElement = document.getElementById('assignedTasksModal');

    const assignedTasksModal =
        bootstrap.Modal.getOrCreateInstance(modalElement);

    try {
        // Retrieve the Razor Pages antiforgery token.
        const token = document.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        if (!token) {
            throw new Error("Antiforgery token not found.");
        }

        const form = document.getElementById("assignedTaskForm");
        const formData = new FormData(form);
        if (acceptTask.disabled) {
            formData.set("AssignedTask.AcceptTask", acceptTask.value);
        }
        if (completedStatus === "completed" && acceptanceStatus === "true") {
            formData.set("AssignedTask.Completed", "true");
        }
        
        const response = await fetch(`?handler=UpdateTaskStatus`, {
            method: "POST",
            credentials: "same-origin",
            headers: {
                "RequestVerificationToken": token
            },
            body: formData
        })

        if (!response.ok) {
            throw new Error(`Request failed: ${response.status}`);
        }

        const result = await response.json();
        if (result.status?.toLowerCase() === "success") {
            Swal.fire({
                icon: "success",
                title: result.status,
                text: result.statusDescription
            }).then(() => {
                window.location.reload();
            });
            assignedTasksModal.hide();
        }
    } catch (e) {
        console.log(e);
        // $(".loadingDiv-parent").fadeOut("slow");

        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "An error occurred while updating task."
        });
    } finally {
        $(".loadingDiv-parent").stop(true, true).fadeOut(100);
    }

}

$(document).ready(function () {

    if ($('#assignedTasksTableTab').length) {
        systemSubMenuTable = $('#assignedTasksTableTab').DataTable({
            responsive: true,
            ordering: false,
            pageLength: 10,
            order: [],
            columnDefs: [
                { orderable: false, targets: 0 }
            ]
        });
    }

    const assignedTasks = JSON.parse(
        document.getElementById('assignedTasksData').textContent
    );

    document.querySelectorAll('select[name="rd_acceptTask"]').forEach((select, index) => {

        const task = assignedTasks[index];

        if (!task) return;

        if (task.AcceptTask) {
            select.value = "true";
            // select.disabled = true;
        } else {
            select.value = "";
            // select.disabled = false;
        }
    });
});
