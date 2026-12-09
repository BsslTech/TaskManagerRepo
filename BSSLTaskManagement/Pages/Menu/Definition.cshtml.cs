using BSSLTaskManagement.ServicesInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using static BSSLTaskManagement.ViewModels.MainMenuSetupViewModels;
using static BSSLTaskManagement.ViewModels.SystemViewModels;

#nullable disable
namespace BSSLTaskManagement.Pages.Menu
{
    public class DefinitionModel(
        ISystemSerivces systemServices,
        IMainMenuSetupServices mainMenuServices) : PageModel
    {
        private readonly ISystemSerivces _systemServices = systemServices;
        private readonly IMainMenuSetupServices _mainMenuServices = mainMenuServices;

        // ─── BOUND PROPERTIES ────────────────────────────────────────────────

        public List<SelectListItem> SystemTypeList { get; set; } = [];

        [BindProperty]
        public SubMenuSetupVM definitionForm { get; set; } = new();

        // ─── PAGE LOAD ───────────────────────────────────────────────────────

        public async Task OnGetAsync()
        {
            await LoadSystemTypesAsync();
        }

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

        // ─── POST — SAVE ─────────────────────────────────────────────────────

        // Handler name is "Save", matching asp-page-handler="Save" in the view
        public async Task<IActionResult> OnPostSaveAsync()
        {
            var result = await _mainMenuServices.DefinitionAsync(definitionForm);

            return new JsonResult(new
            {
                status = result.Status,
                statusDescription = result.StatusDescription
            });
        }
        // ─── AJAX — VIEW TASK ────────────────────────────────────────────────
        // ?handler=TaskByMenu&menuId=5
        public async Task<IActionResult> OnGetTaskByMenuAsync(int menuId)
        {
            var setup = await _mainMenuServices.GetSubMenuSetupSingleAsync(menuId);

            return new JsonResult(new
            {
                taskDefinition = setup?.TaskDefinition
            });
        }
        // ─── AJAX — CASCADE STEP 1 ───────────────────────────────────────────
        // ?handler=ModulesBySystem&systemId=1
        public async Task<IActionResult> OnGetModulesBySystemAsync(int systemId)
        {
            var modules = await _systemServices.GetModulesTypeSystemAsync(systemId);

            var result = modules
                .Select(x => new
                {
                    value = x.ModuleId,
                    text = x.ModuleDescription
                })
                .ToList();

            return new JsonResult(result);
        }

        // ─── AJAX — CASCADE STEP 2 ───────────────────────────────────────────
        // ?handler=MainMenusByModule&systemId=1&moduleId=2
        public async Task<IActionResult> OnGetMainMenusByModuleAsync(int systemId, int moduleId)
        {
            var mainMenus = await _mainMenuServices.GetMainMenusAsync(systemId, moduleId);

            var result = mainMenus
                .Select(x => new
                {
                    value = x.Id,
                    text = x.Description
                })
                .ToList();

            return new JsonResult(result);
        }

        // ─── AJAX — CASCADE STEP 3 ───────────────────────────────────────────
        // ?handler=MenusByMainMenu&mainMenuId=3
        public async Task<IActionResult> OnGetMenusByMainMenuAsync(int mainMenuId)
        {
            var menus = await _mainMenuServices.GetMenuSetupAsync(mainMenuId);

            var result = menus
                .Select(x => new
                {
                    value = x.Id,
                    text = x.MenuName
                })
                .ToList();

            return new JsonResult(result);
        }
    }
}