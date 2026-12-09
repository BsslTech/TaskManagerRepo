using System.ComponentModel;
using BSSLTaskManagement.ServicesInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static BSSLTaskManagement.ViewModels.SystemViewModels;

namespace BSSLTaskManagement.Pages.Menu;

public class SystemSubMenuSetupModel(ISystemSerivces system) : PageModel
{
    public List<GeneralCodesVM> SystemSubMenuList { get; set; } = [];

    [BindProperty]
    public int MenuId { get; set; }

    [BindProperty]
    public List<GeneralCodesVM> SystemSubMenus { get; set; } = [];
    public ResponseVM ResponseMessage { get; set; } = new ResponseVM();
    public async Task<IActionResult> OnGetAsync()
    {
        await LoadSystemSubAsync();
        return Page();
    }

    private async Task LoadSystemSubAsync()
    {
        SystemSubMenuList = await system.GetSystemMenusAsync();
        SystemSubMenus.Clear();
        for (int i = 0; i < 5; i++)
        {
            SystemSubMenus.Add(new GeneralCodesVM
            {
                Id = null,
                Code = "",
                Description = "",
            });
        }
    }

    public async Task<IActionResult> OnGetSubMenusByMenuIdAsync(int menuId)
    {
        var subMenus = await system.GetSystemSubMenusByMenuIdAsync(Convert.ToInt32(menuId));
        string status = subMenus.Count > 0 ? "Success" : "Failed";
        object statDesc = subMenus.Count > 0 ?
            subMenus : "No sub menu found for the selected system menu, please create one.";
        var result = new JsonResult(new
        {
            status,
            statusDescription = statDesc
        });

        return result;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid)
        {
            try
            {
                ResponseMessage = await system.SaveSystemSubMenusByAsync(MenuId, SystemSubMenus);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // Reload the dropdown data before rendering the page.
        await LoadSystemSubAsync();

        return Page();
    }
}