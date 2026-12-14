using BSSLTaskManagement.ServicesInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using static BSSLTaskManagement.ViewModels.MainMenuSetupViewModels;
using static BSSLTaskManagement.ViewModels.SystemViewModels;

#nullable disable
namespace BSSLTaskManagement.Pages.Menu
{
    // Primary constructor injects both services
    // ISystemSerivces        → GetSystemTypesAsync, GetModulesTypeSystemAsync
    // IMainMenuSetupServices → GetMainMenusAsync, GetMenuSetupAsync,
    //                          GetSubMenuSetupListAsync, GetSubMenuSetupSingleAsync,
    //                          SaveSubMenuSetupAsync
    public class SubMenuSetupModel(
        ISystemSerivces systemServices,
        IMainMenuSetupServices mainMenuServices) : PageModel
    {
        private readonly ISystemSerivces _systemServices = systemServices;
        private readonly IMainMenuSetupServices _mainMenuServices = mainMenuServices;

        // ─── BOUND PROPERTIES ────────────────────────────────────────────────────

        // Powers the System Type dropdown on page load
        public List<SelectListItem> SystemTypeList { get; set; } = [];

        // Receives all form field values when Save is clicked (POST)
        // [BindProperty] tells Razor Pages to map incoming POST data to this object
        [BindProperty]
        public SubMenuSetupVM SubMenuForm { get; set; } = new();

        // ─── PAGE LOAD ───────────────────────────────────────────────────────────

        // Runs on first GET request — only System Type dropdown needs pre-loading
        // All other dropdowns load via AJAX as user makes selections
        public async Task OnGetAsync()
        {
            await LoadSystemTypesAsync();
        }

        // Fetches all system types from DB and maps them to SelectListItem
        // SelectListItem is what Razor uses to render <option> tags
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

        // ─── POST — SAVE ─────────────────────────────────────────────────────────

        // Called when the Save button is clicked
        // Returns JSON instead of a redirect because we save via AJAX (no page reload)
        // The frontend reads result.status and result.statusDescription to show alerts
        public async Task<IActionResult> OnPostAsync()
        {
            var result = await _mainMenuServices.SaveSubMenuSetupAsync(SubMenuForm);

            return new JsonResult(new
            {
                status = result.Status,
                statusDescription = result.StatusDescription
            });
        }

        // ─── AJAX — CASCADE STEP 1 ───────────────────────────────────────────────

        // Called by JS when user selects a System Type in either the form or list panel
        // Returns all modules that belong to the selected system
        // URL pattern: ?handler=ModulesBySystem&systemId=1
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

        // ─── AJAX — CASCADE STEP 2 ───────────────────────────────────────────────

        // Called by JS when user selects a Module
        // Needs both systemId AND moduleId because GetMainMenusAsync filters on both
        // URL pattern: ?handler=MainMenusByModule&systemId=1&moduleId=2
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

        // ─── AJAX — CASCADE STEP 3 ───────────────────────────────────────────────

        // Called by JS when user selects a Main Menu
        // Returns all menus under that main menu
        // URL pattern: ?handler=MenusByMainMenu&mainMenuId=3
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

        // ─── AJAX — FETCH LIST ───────────────────────────────────────────────────

        // Called by JS when the Fetch button is clicked in the View List panel
        // Returns all submenus matching the selected module + main menu + menu
        // These populate the results table (S/N, SubMenu Code, SubMenu Name, Page URL)
        // URL pattern: ?handler=SubMenuList&moduleId=1&mainMenuId=2&menuId=3
        public async Task<IActionResult> OnGetSubMenuListAsync(int moduleId, int mainMenuId, string menuId)
        {
            var list = await _mainMenuServices.GetSubMenuSetupListAsync(moduleId, mainMenuId, menuId);

            var result = list.Select(x => new
            {
                id = x.Id,
                subMenuCode = x.SubMenuCode,
                subMenuName = x.SubMenuName,
                pageUrl = x.PageUrl,
                orderNo = x.OrderNo
            });

            return new JsonResult(result);
        }

        // ─── AJAX — SELECT SINGLE RECORD ─────────────────────────────────────────

        // Called by JS when the Select button is clicked on a table row
        // Returns the full details of that submenu record
        // JS uses this to fill every field in the form (including checkboxes + cascade)
        // URL pattern: ?handler=SubMenuById&id=5
        public async Task<IActionResult> OnGetSubMenuByIdAsync(int id)
        {
            var item = await _mainMenuServices.GetSubMenuSetupSingleAsync(id);
            return new JsonResult(item);
        }

        // ─── AJAX — DUPLICATE CHECK ──────────────────────────────────────────────────
        // Checks SubMenuCode, SubMenuName, and PageUrl for duplicates.
        // Excludes the record currently being edited (excludeId = 0 for new records).
        // Returns a flags object so the client knows exactly which fields conflict.
        // URL: ?handler=CheckDuplicate&subMenuCode=X&subMenuName=Y&pageUrl=Z&excludeId=0
        public async Task<IActionResult> OnGetCheckDuplicateAsync(
        string subMenuCode, string subMenuName, string pageUrl, int excludeId = 0)
        {
            // Use the dedicated method — no filter dependencies, always returns all records
            var others = (await _mainMenuServices.GetAllSubMenusAsync())
                .Where(x => x.Id != excludeId)
                .ToList();

            return new JsonResult(new
            {
                subMenuCodeTaken = others.Any(x =>
                    !string.IsNullOrWhiteSpace(subMenuCode) &&
                    string.Equals(x.SubMenuCode?.Trim(), subMenuCode.Trim(), StringComparison.OrdinalIgnoreCase)),

                //subMenuNameTaken = others.Any(x =>
                //    !string.IsNullOrWhiteSpace(subMenuName) &&
                //    string.Equals(x.SubMenuName?.Trim(), subMenuName.Trim(), StringComparison.OrdinalIgnoreCase)),

                //pageUrlTaken = others.Any(x =>
                //    !string.IsNullOrWhiteSpace(pageUrl) &&
                //    string.Equals(x.PageUrl?.Trim(), pageUrl.Trim(), StringComparison.OrdinalIgnoreCase))
            });
        }

        // ─── POST — IMPORT FROM EXCEL ────────────────────────────────────────────

        // Called by JS after the user picks an Excel file and confirms the import.
        // Receives a JSON array of rows parsed client-side by SheetJS.
        // Each row only needs SubMenuCode, SubMenuName, and PageUrl — the minimum
        // required to create a valid submenu entry. The service layer's duplicate
        // check (by SubMenuCode) acts as a second safety net on top of the
        // client-side deduplication already done in excelImportExport.js.
        // URL: POST ?handler=ImportSubMenus   Body: JSON array of SubMenuImportDto
        public async Task<IActionResult> OnPostImportSubMenusAsync()
        {
            // The JS sends a FormData containing:
            //   __RequestVerificationToken  → satisfies antiforgery validation
            //   importData                  → JSON string of the rows array
            //   systemId / moduleId / mainMenuId / menuId → cascade IDs from the list panel
            var importData  = Request.Form["importData"].FirstOrDefault();
            var systemIdStr  = Request.Form["systemId"].FirstOrDefault();
            var moduleIdStr  = Request.Form["moduleId"].FirstOrDefault();
            var mainMenuIdStr = Request.Form["mainMenuId"].FirstOrDefault();
            var menuIdStr    = Request.Form["menuId"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(importData))
                return new JsonResult(new { status = "Error", message = "No data received." });

            // All four cascade IDs are required — every saved row must belong to a menu
            if (!int.TryParse(systemIdStr,  out int systemId)  ||
                !int.TryParse(moduleIdStr,  out int moduleId)  ||
                !int.TryParse(mainMenuIdStr, out int mainMenuId) ||
                !int.TryParse(menuIdStr,    out int menuId))
            {
                return new JsonResult(new { status = "Error", message = "Please select a specific System, Module, Main Menu, and Menu before importing." });
            }

            List<SubMenuImportDto> rows;
            try
            {
                rows = System.Text.Json.JsonSerializer.Deserialize<List<SubMenuImportDto>>(
                    importData,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );
            }
            catch
            {
                return new JsonResult(new { status = "Error", message = "Invalid data format." });
            }

            if (rows == null || rows.Count == 0)
                return new JsonResult(new { status = "Error", message = "No data received." });

            // Pull all existing submenus into a dictionary keyed by SubMenuCode (lowercase).
            // GroupBy first so duplicate codes in the DB don't throw on ToDictionary —
            // when duplicates exist we keep the first occurrence (lowest Id) as the target.
            var existingMap = (await _mainMenuServices.GetAllSubMenusAsync())
                .Where(x => !string.IsNullOrWhiteSpace(x.SubMenuCode))
                .GroupBy(x => x.SubMenuCode.Trim().ToLowerInvariant())
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Id).First());

            int inserted  = 0;
            int updated   = 0;
            int unchanged = 0;
            int skipped   = 0;

            foreach (var row in rows)
            {
                var code = row.SubMenuCode?.Trim();
                if (string.IsNullOrWhiteSpace(code)) { skipped++; continue; }

                var codeKey    = code.ToLowerInvariant();
                var incomingName = row.SubMenuName?.Trim();
                var incomingUrl  = row.PageUrl?.Trim();

                var vm = new SubMenuSetupVM
                {
                    SystemId      = systemId,
                    ModuleSetupId = moduleId,
                    MainMenuId    = mainMenuId,
                    MenuId        = menuId,
                    SubMenuCode   = code,
                    SubMenuName   = incomingName,
                    PageUrl       = incomingUrl,
                    AccessType    = "R"   // default: Read Only — editable after import
                };

                if (existingMap.TryGetValue(codeKey, out var existing))
                {
                    // Code already exists — only update if SubMenuName or PageUrl changed
                    bool nameChanged = !string.Equals(
                        existing.SubMenuName?.Trim(), incomingName,
                        StringComparison.OrdinalIgnoreCase);
                    bool urlChanged = !string.Equals(
                        existing.PageUrl?.Trim(), incomingUrl,
                        StringComparison.OrdinalIgnoreCase);

                    if (!nameChanged && !urlChanged) { unchanged++; continue; }

                    // Pass the existing Id so SaveSubMenuSetupAsync performs an UPDATE
                    vm.Id         = existing.Id;
                    vm.AccessType = existing.AccessType ?? "R"; // preserve original access type

                    var result = await _mainMenuServices.SaveSubMenuSetupAsync(vm);
                    if (result.Status == "Success") updated++;
                    else skipped++;
                }
                else
                {
                    // New code — INSERT
                    var result = await _mainMenuServices.SaveSubMenuSetupAsync(vm);
                    if (result.Status == "Success")
                    {
                        existingMap[codeKey] = vm; // prevent intra-batch insert dupes
                        inserted++;
                    }
                    else skipped++;
                }
            }

            var parts = new List<string>();
            if (inserted  > 0) parts.Add($"{inserted} inserted");
            if (updated   > 0) parts.Add($"{updated} updated");
            if (unchanged > 0) parts.Add($"{unchanged} unchanged");
            if (skipped   > 0) parts.Add($"{skipped} skipped");

            bool anyChange = inserted + updated > 0;
            return new JsonResult(new
            {
                status    = anyChange ? "Success" : "Error",
                inserted,
                updated,
                unchanged,
                skipped,
                message   = anyChange
                    ? string.Join(", ", parts) + "."
                    : $"No changes made. {string.Join(", ", parts)}."
            });
        }

        // ─── DTO — EXCEL IMPORT ROW ──────────────────────────────────────────────

        // Matches the three columns the exported/imported Excel sheet contains.
        // Property names must match the JSON keys sent by the JS component exactly
        // (case-insensitive by default in System.Text.Json).
        public class SubMenuImportDto
        {
            public string SubMenuCode { get; set; }
            public string SubMenuName { get; set; }
            public string PageUrl { get; set; }
        }
    }
}