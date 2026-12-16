using BSSLTaskManagement.ServicesInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static BSSLTaskManagement.ViewModels.SystemViewModels;

namespace BSSLTaskManagement.Pages.Menu;

public class SystemDropdownSetupModel(ISystemSerivces system) : PageModel
{
	[BindProperty]
	public List<SystemDropDownVM> SystemDropdownSubMenu { get; set; } = [];
	public ResponseVM SavedResponse { get; set; } = new();
	public List<GeneralCodesVM> SystemDropdownMenuList { get; set; } = [];
	public List<GeneralCodesVM> SubSystemDropdownMenuList {get; set; } = [];
	public async Task<IActionResult> OnGetAsync()
	{
		SystemDropdownMenuList = await system.GetSystemMenusAsync();
		return Page();
	}

	public async Task<IActionResult> OnGetSubMenusByMenuIdAsync(int menuId)
	{
		var subMenus = await system.GetSystemSubMenusByMenuIdAsync(Convert.ToInt32(menuId));
		string status = subMenus.Count > 0 ? "Success" : "Failed";
		if (subMenus.Count == 0)
		{
			status = "info";
		}
		SubSystemDropdownMenuList = subMenus;
		object statDesc = subMenus.Count > 0
		? "Submenus retrieved successfully." : "";

		var result = new JsonResult(new
		{
			status,
			statusDescription = statDesc,
			data = subMenus
		});

		return result;
	}

	public async Task<IActionResult> OnGetSubMenuByMenuIdAsync(int menuId, int subMenuId)
	{
		SystemDropdownSubMenu = await system.GetSystemDropDownValuesByMenuIdAsync(menuId, subMenuId);

		var result = new JsonResult(new
		{
			status = SystemDropdownSubMenu.Count > 0 ? "success" : "info",
			statusDescription = SystemDropdownSubMenu.Count > 0
				? "Submenu retrieved successfully." : "Submenu not found.",
			data = SystemDropdownSubMenu
		});

		return result;
	}

	public async Task<IActionResult> OnPostSubMenuByMenuIdAsync(
    int menuId,
    int subMenuId,
    List<SystemDropDownVM> systemDropdownSubMenu)
	{
		try
		{
			if (menuId <= 0 || subMenuId <= 0)
			{
				return new JsonResult(new
				{
					status = "Failed",
					statusDescription = "Please select a System Menu and Sub-Menu."
				});
			}

			SavedResponse = await system.SaveSystemDropDownValuesByMenuIdAsync(
				menuId,
				subMenuId,
				systemDropdownSubMenu);

			return new JsonResult(new
			{
				status = SavedResponse.Status,
				statusDescription = SavedResponse.StatusDescription
			});
		}
		catch (Exception ex)
		{
			return new JsonResult(new
			{
				status = "Failed",
				statusDescription = "An error occurred while saving dropdown records."
			});
		}
	}
}
