using static BSSLTaskManagement.ViewModels.SystemViewModels;
using static BSSLTaskManagement.ViewModels.TaskAssignmentViewModels;

namespace BSSLTaskManagement.ServicesInterfaces.TaskAssigmentServices;

public interface IAssignTaskServices
{
    Task<ResponseVM> SaveAssignedTaskAsync(TaskDetailsVM taskDetails);
    Task<List<TasksAssignedToStaffVM>> GetTasksAssignedToStaffByIdAsync(int? staffId);
    Task<ResponseVM?> SaveUpdatedTaskByUserIdAsync(
        int? staffId, TasksAssignedToStaffVM taskDetails);
}
