async function onSystemTypeChange() {
	$(".loadingDiv-parent").fadeIn("fast");
    const systemId = document.getElementById('systemTypeId').value;
    const moduleDropdown = document.getElementById('moduleName');

    moduleDropdown.innerHTML = '<option value="">--Select Module Name--</option>';
	moduleDropdown.disabled = true;

    try {
		if (!systemId) {
			moduleDropdown.disabled = true;
			return;
		}


        const response = await fetch(`?handler=ModulesBySystem&systemId=${systemId}`);

        if (!response.ok) {
			console.error(`Failed to fetch modules for this system type, status: ${response.status}`);
			Swal.fire({
                icon: "error",
                title: "Oops...",
                text: `Failed to fetch modules for this system type, status: ${response.status}`
            });
            throw new Error('Failed to fetch modules');
        }


        const modules = await response.json();

        modules.forEach(module => {
            moduleDropdown.add(new Option(module.text, module.value));
        });


        moduleDropdown.disabled = modules.length === 0;

		if (modules.length === 0) {
			console.warn(`No modules available for systemId: ${systemId}`);
            Swal.fire({
                icon: "info",
                title: "Information",
                text: "No modules are available for the selected system type."
            });
            // return;
        }

    } catch (error) {
        console.error('Error fetching modules:', error);
		Swal.fire({
			icon: "error",
			title: "Oops...",
			text: "An error occurred while fetching modules. Please try again later."
		});
    } finally {
		$(".loadingDiv-parent").stop(true, true).fadeOut(100);
	}
}

async function onModuleChange() {
	$(".loadingDiv-parent").fadeIn("fast");
	const systemId = document.getElementById('systemTypeId').value;
    const moduleId = document.getElementById('moduleName').value;
	const mainMenuDropdown = document.getElementById('mainMenuName');

	mainMenuDropdown.innerHTML = '<option value="">--Select Main Menu Name--</option>';
	mainMenuDropdown.disabled = true;

	try {
		if (!systemId || !moduleId) {
			mainMenuDropdown.disabled = true;
			return;
		}

		const response = await fetch(`?handler=MainMenusByModule&systemId=${systemId}&moduleId=${moduleId}`);

		if (!response.ok) {
			console.error(`Failed to fetch main menus for this module name, status: ${response.status}`);
			Swal.fire({
                icon: "error",
                title: "Oops...",
                text: `Failed to fetch main menus for this module name, status: ${response.status}`
            });
			throw new Error('Failed to fetch main menus');
		}

		const mainMenus = await response.json();

		mainMenus.forEach(mainMenu => {
			mainMenuDropdown.add(new Option(mainMenu.text, mainMenu.value));
		});

		mainMenuDropdown.disabled = mainMenus.length === 0;

		if (mainMenus.length === 0) {
			console.warn(`No main menus available for systemId: ${systemId} and moduleId: ${moduleId}`);
			Swal.fire({
				icon: "info",
				title: "Information",
				text: "No main menus are available for the selected system type and module."
			});
		}

	} catch (error) {
		console.error('Error fetching main menus:', error);
		Swal.fire({
			icon: "error",
			title: "Oops...",
			text: "An error occurred while fetching main menus. Please try again later."
		});
	} finally {
		$(".loadingDiv-parent").stop(true, true).fadeOut(100);
	}
}

async function onMainMenuChange() {
	$(".loadingDiv-parent").fadeIn("fast");
	const systemId = document.getElementById('systemTypeId').value;
	const moduleId = document.getElementById('moduleName').value;
	const mainMenuId = document.getElementById('mainMenuName').value;
	const menuDropdown = document.getElementById('menuName');

	menuDropdown.innerHTML = '<option value="">--Select Menu Name--</option>';
	menuDropdown.disabled = true;

	try {
		if (!systemId || !moduleId || !mainMenuId) {
			menuDropdown.disabled = true;
			return;
		}

		const response = await fetch(`?handler=MenusByMainMenu&mainMenuId=${mainMenuId}`);

		if (!response.ok) {
			console.error(`Failed to fetch menus for this main menu name, status: ${response.status}`);
			Swal.fire({
				icon: "error",
				title: "Oops...",
				text: `Failed to fetch menus for this main menu name, status: ${response.status}`
			});
			throw new Error('Failed to fetch menus');
		}

		const menus = await response.json();

		menus.forEach(menu => {
			menuDropdown.add(new Option(menu.text, menu.value));
		});

		menuDropdown.disabled = menus.length === 0;

		if (menus.length === 0) {
			console.warn(`No menus available for systemId: ${systemId}, moduleId: ${moduleId}, and mainMenuId: ${mainMenuId}`);
			Swal.fire({
				icon: "info",
				title: "Information",
				text: "No menus are available for the selected system type, module, and main menu."
			});
		}

	} catch (error) {
		console.error('Error fetching menus:', error);
		Swal.fire({
			icon: "error",
			title: "Oops...",
			text: "An error occurred while fetching menus. Please try again later."
		});
	} finally {
		$(".loadingDiv-parent").stop(true, true).fadeOut(100);
	}
}

async function onMenuChange() {
	$(".loadingDiv-parent").fadeIn("fast");
	const menuId = document.getElementById('menuName').value;
	const taskDefinitionInput = document.getElementById('staffTask');

	taskDefinitionInput.value = '';

	try {
		if (!menuId) {
			Swal.fire({
				icon: "warning",
				title: "Warning",
				text: "No menu is selected"
			})
			return;
		}

		const response = await fetch(`?handler=TaskDefinitionByMenuId&menuId=${encodeURIComponent(menuId)}`);

		if (!response.ok) {
			console.error(`Failed to fetch task for this menu, status: ${response.status}`);
			Swal.fire({
				icon: "error",
				title: "Oops...",
				text: `Failed to fetch task for this menu, status: ${response.status}`
			});
			throw new Error('Failed to fetch task');
		}

		const result = await response.json();
		taskDefinitionInput.value = result.taskDefinition ?? '';

	} catch (error) {
		console.error('Error fetching task:', error);
		Swal.fire({
			icon: "error",
			title: "Oops...",
			text: "An error occurred while fetching the task. Please try again later."
		});
	} finally {
		$(".loadingDiv-parent").stop(true, true).fadeOut(100);
	}
}

document.addEventListener("DOMContentLoaded", function () {

    const startDate = document.getElementById("startDate");
    const endDate = document.getElementById("endDate");

    // Get today's date in local time (YYYY-MM-DD)
    function getToday() {
        const today = new Date();

        const year = today.getFullYear();
        const month = String(today.getMonth() + 1).padStart(2, '0');
        const day = String(today.getDate()).padStart(2, '0');

        return `${year}-${month}-${day}`;
    }

    // Prevent selecting past dates
    startDate.min = getToday();
    endDate.min = getToday();

    // Update End Date restriction when Start Date changes
    startDate.addEventListener("change", function () {

        endDate.min = startDate.value || getToday();

        // Clear End Date if it is earlier than Start Date
        if (endDate.value && endDate.value < startDate.value) {
            endDate.value = "";
        }
    });

});