using static BSSLTaskManagement.ViewModels.SystemViewModels;
using static BSSLTaskManagement.ViewModels.TaskAssignmentViewModels;

namespace BSSLTaskManagement.ServicesInterfaces.TaskAssigmentServices;

public interface IAssignTaskServices
{
    Task<ResponseVM> SaveAssignedTaskAsync(TaskDetailsVM taskDetails);
}
