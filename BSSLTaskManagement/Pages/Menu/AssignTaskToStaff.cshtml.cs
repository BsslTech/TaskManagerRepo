using BSSLTaskManagement.ServicesInterfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using static BSSLTaskManagement.ViewModels.MainMenuSetupViewModels;
using static BSSLTaskManagement.ViewModels.SystemViewModels;
using static BSSLTaskManagement.ViewModels.TaskAssignmentViewModels;
using static TaskManagement.IdentityLib;

namespace BSSLTaskManagement.Pages.Menu;

public class AssignTaskToStaffModel(ISystemSerivces systemServices, IMainMenuSetupServices mainMenuServices, UserManager<TaskIdentityUser> userManager) : PageModel
{
	private readonly ISystemSerivces _systemServices = systemServices;
	private readonly IMainMenuSetupServices _mainMenuServices = mainMenuServices;
	private readonly UserManager<TaskIdentityUser> _userManager = userManager;
	public List<SelectListItem> SystemTypeList { get; set; } = [];
	[BindProperty]
	public TaskDetailsVM TaskDetails { get; set; } = new();
    public async Task OnGetAsync()
	{
		var user = await _userManager.GetUserAsync(User);
	 var now = DateTime.Now;
		TaskDetails = new TaskDetailsVM
		{
			AssignedBy = user?.Email ?? "",
			AssignedDate = now,
			TaskReferenceNumber = $"TASK/{now:yyyyMMdd}/{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
        };
        await LoadSystemTypesAsync();
	}

	// fetches the system types from the database and saves them in the SystemTypeList property
	private async Task LoadSystemTypesAsync()
	{
		var systemTypes = await _systemServices.GetSystemTypesAsync();
		SystemTypeList = systemTypes
			.Select(x => new SelectListItem
			{
				Value = x.SystemId.ToString(),
				Text = x.SystemDescription
			}).ToList();
	}

	// fetches the modules for a given system type and returns them as a JSON result
	public async Task<IActionResult> OnGetModulesBySystemAsync(int systemId)
	{
		var modules = await _systemServices.GetModulesTypeSystemAsync(systemId);

		var result = modules.Select(x => new
		{
			value = x.ModuleId,
			text = x.ModuleDescription
		});

		return new JsonResult(result);
	}

	// fetches the main menus for a given system type and module and returns them as a JSON result
	public async Task<IActionResult> OnGetMainMenusByModuleAsync(int systemId, int moduleId)
	{
		var mainMenus = await _mainMenuServices.GetMainMenusAsync(systemId, moduleId);

		var result = mainMenus.Select(x => new
		{
			value = x.Id,
			text = x.Description
		});

		return new JsonResult(result);
	}

	// fetches the menus for a given main menu and returns them as a JSON result
	public async Task<IActionResult> OnGetMenusByMainMenuAsync(int mainMenuId)
	{
		var menus = await _mainMenuServices.GetMenuSetupAsync(mainMenuId);

		var result = menus.Select(x => new
		{
			value = x.Id,
			text = x.MenuName
		});

		return new JsonResult(result);
	}
	
	// fetches the task definition for a given menu and returns it as a JSON result
	// public async Task<IActionResult> OnGetTaskDefinitionByMenuIdAsync(int menuId)
	// {
	// 	var taskDefinition = await _mainMenuServices.GetTaskDefinitionByMenuIdAsync(menuId);

	// 	return new JsonResult(new
	// 	{
	// 		taskDefinition
	// 	});
	// }
}
