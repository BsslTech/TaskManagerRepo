using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BSSLTaskManagement.ServicesInterfaces;
using BSSLTaskManagement.ServicesInterfaces.TaskAssigmentServices;
using static BSSLTaskManagement.ViewModels.SystemViewModels;
using static BSSLTaskManagement.ViewModels.TaskAssignmentViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using static TaskManagement.IdentityLib;


namespace BSSLTaskManagement.Pages.Menu;

public class AssignedTasksModel(ISystemSerivces systemServices, IAssignTaskServices taskServices, UserManager<TaskIdentityUser> userManager) : PageModel
{
	private readonly ISystemSerivces _systemServices = systemServices;
	private readonly IAssignTaskServices _taskServices = taskServices;
	private readonly UserManager<TaskIdentityUser> _userManager = userManager;
	public List<TasksAssignedToStaffVM> AssignedTasks { get; set; } = [];
	[BindProperty]
	public TasksAssignedToStaffVM AssignedTask { get; set; }
	public ResponseVM UpdateResponse { get; set; } = new();
	private async Task LoadSystemTypesAsync()
	{
		var user = await _userManager.GetUserAsync(User);
		AssignedTasks = await _taskServices.GetTasksAssignedToStaffByIdAsync(user.UserID);
		AssignedTasks = AssignedTasks.OrderBy(task => task.AcceptTask)
						.ThenBy(task => task.Completed).ToList();
	}
	public async Task<IActionResult> OnGetAsync()
	{
		await LoadSystemTypesAsync();
		return Page();
	}
	public async Task<IActionResult> OnPostUpdateTaskStatusAsync()
	{
		try
		{
			var user = await _userManager.GetUserAsync(User);
			UpdateResponse = await _taskServices.SaveUpdatedTaskByUserIdAsync(
				user.UserID, AssignedTask);

			return new JsonResult(new
			{
				Status = UpdateResponse.Status,
				StatusDescription = UpdateResponse.StatusDescription
			});
		}
		catch (Exception ex)
		{
			return new JsonResult(new
			{
				Status = "Failed",
				StatusDescription = "An error occurred while updating task."
			});
		}
	}
}