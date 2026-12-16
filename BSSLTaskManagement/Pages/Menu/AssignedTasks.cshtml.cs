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
		Console.WriteLine("---------start-------------");
		foreach (var task in AssignedTasks)
		{
			foreach (var property in task.GetType().GetProperties())
			{
				Console.WriteLine($"{property.Name}: {property.GetValue(task)}");
			}

			Console.WriteLine("---------end-------------");
		}
	}
	public async Task<IActionResult> OnGetAsync()
	{
		await LoadSystemTypesAsync();
		return Page();
	}
	public async Task<IActionResult> OnPostUpdateTaskStatusAsync()
	{
		Console.WriteLine("entring method");
		try
		{
			Console.WriteLine("in try block");
			var user = await _userManager.GetUserAsync(User);
			UpdateResponse = await _taskServices.SaveUpdatedTaskByUserIdAsync(
				user.UserID, AssignedTask);

			Console.WriteLine("---------post start-------------");
			foreach (var property in AssignedTask.GetType().GetProperties())
			{
				Console.WriteLine($"{property.Name}: {property.GetValue(AssignedTask)}");
			}

			Console.WriteLine("---------post end-------------");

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