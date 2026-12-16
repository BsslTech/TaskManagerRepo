console.log("starting AssignedTasks.js loaded");
async function OpenTaskModal(taskReferenceNumber) {
	console.log("AssignedTasks.js loaded");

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
            
        // const modalResponse = await fetch(
        //         `?handler=TaskDetailsForModal&TaskReferenceNumber=${encodeURIComponent(taskReferenceNumber)}`);

        // if (!modalResponse.ok){
        //     const text = await modalResponse.text();

        //     Swal.fire({
        //         icon: "error",
        //         title: "Oops...",
        //         text: `Request failed: ${modalResponse.status}, ${text}`
        //     })
        //     assignedTasksModal.hide();
        //     return
        // }

        // if (!result) {
        //     Swal.fire({
        //         icon: "error",
        //         title: "Oops...",
        //         text: "Task details not found."
        //     });
        //     assignedTasksModal.hide();
        //     return;
        // }

        // result = result.data
        // console.log("the data result:")
        // console.table(result)

        // let result = await modalResponse.json();
        const assignedTasks = JSON.parse(
            document.getElementById('assignedTasksData').textContent
        );

        // console.log("Selected reference:", taskReferenceNumber);
        // console.log("Assigned tasks:", assignedTasks);
        // console.log("First task:", assignedTasks[0]);
        // console.log("First task reference:", assignedTasks[0]?.TaskReferenceNumber);

        const result = assignedTasks.find(
            task => task.TaskReferenceNumber === taskReferenceNumber
        );

        console.log(`the result: ${result}`)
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

        // // Display modal
        // const modalElement = document.getElementById('assignedTasksModal');

        // const assignedTasksModal =
        //     bootstrap.Modal.getOrCreateInstance(modalElement);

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
    console.log("submit clicked");
    const acceptTask = document.getElementById("acceptTask");
    const acceptanceStatus = acceptTask.value;
    const completedStatus = document.getElementById("completed").value;
    if (acceptanceStatus === null || acceptanceStatus === "") {
        console.log("acceptanceStatus error");
        Swal.fire({
            icon: "error",
            title: "Not allowed",
            text: "You must accept the task to proceed"
        });
        return;
    }
    // if (completedStatus) {
    //     console.log("acceptanceStatus error");
    //     Swal.fire({
    //         icon: "error",
    //         title: "Not allowed",
    //         text: "You must accept the task to proceed"
    //     });
    //     return;
    // }

    $(".loadingDiv-parent").fadeIn("fast");
    console.log("loader activated");

    // Display modal
    const modalElement = document.getElementById('assignedTasksModal');

    const assignedTasksModal =
        bootstrap.Modal.getOrCreateInstance(modalElement);

    try {
        // Retrieve the Razor Pages antiforgery token.
        const token = document.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        console.log(`fetched token: ${token}`);
        if (!token) {
            console.log("token not found");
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
        for (const [key, value] of formData.entries()) {
            console.log(`${key}: ${value}`);
        }

        const response = await fetch(`?handler=UpdateTaskStatus`, {
            method: "POST",
            credentials: "same-origin",
            headers: {
                "RequestVerificationToken": token
            },
            body: formData
        })

        console.log("reaching out to post method");
        if (!response.ok) {
            console.log("response is not ok");
            throw new Error(`Request failed: ${response.status}`);
        }

        const result = await response.json();
        console.log("json conversion done");
        if (result.status?.toLowerCase() === "success") {
            Swal.fire({
                icon: "success",
                title: result.status,
                text: result.statusDescription
            }).then(() => {
                window.location.reload();
            });
            console.log("all good");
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


// async function UpdateTask2(button) {
//     console.log("submit clicked");

//     const form = document.getElementById("assignedTaskForm2");

//     // Get all task rows
//     const rows = form.querySelectorAll("#assignedTasksTableBody tr");

//     // Get the selected acceptance dropdown
//     // For now, this example submits the first row.
//     const row = rows[0];

//     const acceptanceSelect = row?.querySelector(
//         'select[name="rd_acceptTask"]'
//     );

//     if (!acceptanceSelect || acceptanceSelect.value === "") {
//         Swal.fire({
//             icon: "error",
//             title: "Not allowed",
//             text: "You must accept or reject the task."
//         });
//         return;
//     }

//     $(".loadingDiv-parent").fadeIn("fast");

//     try {
//         const token = form.querySelector(
//             'input[name="__RequestVerificationToken"]'
//         )?.value;

//         if (!token) {
//             throw new Error("Antiforgery token not found.");
//         }

//         const taskReferenceNumber = row.querySelector(
//             'input[name="TaskReferenceNumber"]'
//         )?.value;

//         const assignedTasksList = JSON.parse(
//             document.getElementById('assignedTasksData').textContent
//         );
//         const CommentObservationVal = assignedTasksList.find(
//             task => task.TaskReferenceNumber === taskReferenceNumber
//         );

//         const formData = new FormData();

//         formData.append(
//             "AssignedTask.TaskReferenceNumber",
//             taskReferenceNumber
//         );

//         formData.append(
//             "AssignedTask.AcceptTask",
//             acceptanceSelect.value
//         );

//         formData.append(
//             "AssignedTask.CommentObservation",
//             CommentObservationVal.CommentObservation
//         );

//         for (const [key, value] of formData.entries()) {
//             console.log(`${key}: ${value}`);
//         }

//         const response = await fetch("?handler=UpdateTaskStatus", {
//             method: "POST",
//             credentials: "same-origin",
//             headers: {
//                 "RequestVerificationToken": token
//             },
//             body: formData
//         });

//         if (!response.ok) {
//             throw new Error(`Request failed: ${response.status}`);
//         }

//         const result = await response.json();

//         if (result.status?.toLowerCase() === "success") {
//             Swal.fire({
//                 icon: "success",
//                 title: result.status,
//                 text: result.statusDescription
//             }).then(() => window.location.reload());
//         } else {
//             Swal.fire({
//                 icon: "error",
//                 title: result.status || "Failed",
//                 text: result.statusDescription
//             });
//         }

//     } catch (e) {
//         console.error(e);

//         Swal.fire({
//             icon: "error",
//             title: "Oops...",
//             text: "An error occurred while updating task."
//         });

//     } finally {
//         $(".loadingDiv-parent").stop(true, true).fadeOut(100);
//     }
// }


$(document).ready(function () {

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
console.log("exiting AssignedTasks.js loaded");
