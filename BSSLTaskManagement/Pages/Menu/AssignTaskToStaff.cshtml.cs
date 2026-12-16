using BSSLTaskManagement.ServicesInterfaces;
using BSSLTaskManagement.ServicesInterfaces.TaskAssigmentServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;
using TaskManagement;
using static BSSLTaskManagement.ViewModels.MainMenuSetupViewModels;
using static BSSLTaskManagement.ViewModels.SystemViewModels;
using static BSSLTaskManagement.ViewModels.TaskAssignmentViewModels;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;
using static TaskManagement.IdentityLib;

namespace BSSLTaskManagement.Pages.Menu;

public class AssignTaskToStaffModel(
    ISystemSerivces systemServices,
    IMainMenuSetupServices mainMenuServices,
    IAssignTaskServices assignTaskServices,
    UserManager<TaskIdentityUser> userManager,
    IUserManagementServices userManagementServices,
    TaskDbContext context) : PageModel
{
    private readonly ISystemSerivces _systemServices = systemServices;
    private readonly IMainMenuSetupServices _mainMenuServices = mainMenuServices;
    private readonly IAssignTaskServices _assignTaskServices = assignTaskServices;
    private readonly UserManager<TaskIdentityUser> _userManager = userManager;
    private readonly IUserManagementServices _userManagementServices = userManagementServices;
    private readonly TaskDbContext _context = context;

    public List<SelectListItem> SystemTypeList { get; set; } = [];

    [BindProperty]
    public TaskDetailsVM TaskDetails { get; set; } = new();

    // ─── PAGE LOAD ───────────────────────────────────────────

    public async Task OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        var now = DateTime.Now;
        Console.WriteLine($"xxxxxxxxxxxxx user ID: {user.UserID}");

        TaskDetails = new TaskDetailsVM
        {
            AssignedBy = user?.Email ?? "",
            AssignedDate = now,
            TaskReferenceNumber = $"TASK/{now:yyyyMMdd}/{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}"
        };

        await LoadSystemTypesAsync();
    }

    // fetches the system types from the database and saves them in SystemTypeList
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

    // ─── AJAX — CASCADE ──────────────────────────────────────

    // ?handler=ModulesBySystem&systemId=1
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

    // ?handler=MainMenusByModule&systemId=1&moduleId=2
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

    // ?handler=MenusByMainMenu&mainMenuId=3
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

    // ─── AJAX — VIEW TASK ────────────────────────────────────

    // ?handler=ViewTasks&menuId=5
    // ?handler=ViewTasks&menuId=5
    public async Task<IActionResult> OnGetViewTasksAsync(int menuId)
    {
        var latestRef = await _context.TaskAssignTab
            .AsNoTracking()
            .Where(x => x.MenusetupTabId == menuId)
            .OrderByDescending(x => x.Id)
            .Select(x => x.TaskReferenceNumber)
            .FirstOrDefaultAsync();

        if (latestRef == null)
            return new JsonResult(Array.Empty<object>());

        var rows = await _context.TaskAssignTab
            .AsNoTracking()
            .Where(x => x.MenusetupTabId == menuId && x.TaskReferenceNumber == latestRef)
            .OrderBy(x => x.Id)
            .ToListAsync();

        // Map each staff key to its name
        var staff = await _userManagementServices.GetStaffDetailsAsync();
        var names = staff
            .Where(s => s.Id.HasValue)
            .ToDictionary(s => s.Id!.Value, s => s.StaffName);

        var result = rows.Select(x => new
        {
            staffId = x.StaffTabId,
            staffName = x.StaffTabId.HasValue && names.TryGetValue(x.StaffTabId.Value, out var n) ? n : "",
            taskName = x.TaskDescription,
            startDate = x.StartDate,
            endDate = x.EndDate
        }).ToList();

        return new JsonResult(result);
    }
    // ─── POST — SAVE ─────────────────────────────────────────


    public async Task<IActionResult> OnPostSaveAsync()
    {
        Console.WriteLine("in OnPostSaveAsync method: vvvvvvvvvvvvvvvvvv");
        var user = await _userManager.GetUserAsync(User);
        TaskDetails.AssignedBy = user?.Email ?? "";
        TaskDetails.AssignedDate = DateTime.Now;

        // Drop rows the user left completely blank
        TaskDetails.TaskAssignList = TaskDetails.TaskAssignList
            .Where(x => x.StaffId.HasValue
                     || !string.IsNullOrWhiteSpace(x.TaskName)
                     || x.StartDate.HasValue
                     || x.EndDate.HasValue)
            .ToList();

        var result = await _assignTaskServices.SaveAssignedTaskAsync(TaskDetails);

        return new JsonResult(new
        {
            status = result.Status,
            statusDescription = result.StatusDescription
        });
    }
    // ?handler=StaffList
    public async Task<IActionResult> OnGetStaffListAsync()
    {
        var staff = await _userManagementServices.GetStaffDetailsAsync();

        var result = staff.Select(x => new
        {
            value = x.Id,          // numeric key that the save validates
            code = x.StaffId,      // staff code, shown in the table
            name = x.StaffName     // staff name, shown in the table
        }).ToList();

        return new JsonResult(result);
    }
}


//#if () {
//    Console.WriteLine("Press any key to exit...");
//    Console.ReadKey();
//}