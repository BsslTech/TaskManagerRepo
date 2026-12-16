using Microsoft.EntityFrameworkCore;
using TaskManagement;
using TaskManagement.Models;
using static BSSLTaskManagement.ViewModels.SystemViewModels;
using static BSSLTaskManagement.ViewModels.TaskAssignmentViewModels;
using static BSSLTaskManagement.ViewModels.UserManagementViewModels;

namespace BSSLTaskManagement.ServicesInterfaces.TaskAssigmentServices;

public class AssignTaskServices(IUserManagementServices _userManagementServices, TaskDbContext _context) : IAssignTaskServices
{

    public async Task<ResponseVM> SaveAssignedTaskAsync(TaskDetailsVM taskDetails)
    {
        var response = new ResponseVM();

        try
        {
            // 1. Validate request
            var validation = ValidateTaskRequest(taskDetails);

            if (validation != null)
                return validation;

            // 2. Retrieve staff list
            var staffList = await _userManagementServices.GetStaffDetailsAsync();

            // 3. Validate assigned staff
            var staffValidation = ValidateAssignedStaff(taskDetails, staffList);

            if (staffValidation != null)
                return staffValidation;

            // 4. Retrieve existing task assignments
            var existingTasks = await GetExistingTaskAssignmentsAsync(
                taskDetails.TaskReferenceNumber);

            // 5. Remove assignments not included in the new submission
            RemoveUnassignedStaff(existingTasks, taskDetails.TaskAssignList);

            // 6. Update existing assignments and insert new ones
            await ProcessTaskAssignmentsAsync(taskDetails, existingTasks);

            // 7. Save changes
            await _context.SaveChangesAsync();

            response.Status = "Success";
            response.StatusDescription = "Task assignments saved successfully.";
        }
        catch (Exception ex)
        {
            response.Status = "Error";
            response.StatusDescription = $"An error occurred: {ex.Message}";
        }

        return response;
    }
    private ResponseVM? ValidateTaskRequest(TaskDetailsVM taskDetails)
    {
        if (taskDetails == null)
            return Failed("Invalid task details supplied.");

        // 1. Reference number
        if (string.IsNullOrWhiteSpace(taskDetails.TaskReferenceNumber))
            return Failed("Task Reference Number is required.");

        // 2. Dropdowns, in the order they appear on the page
        if (taskDetails.SystemId == null || taskDetails.SystemId <= 0)
            return Failed("Select system type");

        if (taskDetails.ModuleId == null || taskDetails.ModuleId <= 0)
            return Failed("Select module name");

        if (taskDetails.MainMenuId == null || taskDetails.MainMenuId <= 0)
            return Failed("Select main menu name");

        if (taskDetails.MenuId == null || taskDetails.MenuId <= 0)
            return Failed("Select menu name");

        // 3. At least one row
        if (taskDetails.TaskAssignList == null || taskDetails.TaskAssignList.Count == 0)
            return Failed("Please assign the task to at least one staff member.");

        // ... the row checks stay the same ...
    
    
        if (taskDetails.TaskAssignList.Any(x =>
            string.IsNullOrWhiteSpace(x.TaskName)))
            return Failed("Task description is required.");

        if (taskDetails.TaskAssignList.Any(x =>
            !x.StartDate.HasValue || !x.EndDate.HasValue))
            return Failed("Start Date and End Date are required.");

        if (taskDetails.TaskAssignList.Any(x =>
            x.StartDate > x.EndDate))
            return Failed("Start Date cannot be greater than End Date.");

        var duplicateStaff = taskDetails.TaskAssignList
            .GroupBy(x => x.StaffId)
            .Any(g => g.Count() > 1);

        if (duplicateStaff)
            return Failed("Duplicate staff assignments are not allowed.");

        return null;
    }
    private ResponseVM? ValidateAssignedStaff(
    TaskDetailsVM taskDetails,
    IEnumerable<StaffTabVM> staffList)
    {
        if (staffList == null || !staffList.Any())
            return Failed("No staff records were found.");

        // Same key the StaffList handler sends as "value" (StaffTabVM.Id)
        var validStaffIds = staffList
            .Where(x => x.Id.HasValue)
            .Select(x => x.Id.Value)
            .ToHashSet();

        var invalidStaffIds = taskDetails.TaskAssignList
            .Where(x => x.StaffId == null || !validStaffIds.Contains(x.StaffId.Value))
            .Select(x => x.StaffId?.ToString() ?? "(empty)")
            .ToList();

        if (invalidStaffIds.Any())
            return Failed(
                $"The following Staff IDs do not exist: {string.Join(", ", invalidStaffIds)}.");

        return null;
    }
    private async Task<List<TaskAssignTab>> GetExistingTaskAssignmentsAsync(
    string taskReferenceNumber)
    {
        return await _context.TaskAssignTab
            .Where(x => x.TaskReferenceNumber == taskReferenceNumber)
            .ToListAsync();
    }
    private void RemoveUnassignedStaff(
    List<TaskAssignTab> existingTasks,
    List<AssignTaskVM> newTaskList)
    {
        var submittedStaffIds = newTaskList
            .Select(x => x.StaffId!.Value)
            .ToHashSet();

        var tasksToRemove = existingTasks
            .Where(x => !x.StaffTabId.HasValue ||
                        !submittedStaffIds.Contains(x.StaffTabId.Value))
            .ToList();

        if (tasksToRemove.Any())
        {
            _context.TaskAssignTab.RemoveRange(tasksToRemove);
        }
    }
    private async Task ProcessTaskAssignmentsAsync(
    TaskDetailsVM taskDetails,
    List<TaskAssignTab> existingTasks)
    {
        foreach (var item in taskDetails.TaskAssignList)
        {
            var existingTask = existingTasks.FirstOrDefault(x =>
                x.StaffTabId == item.StaffId);

            if (existingTask != null)
            {
                UpdateTaskAssignment(existingTask, taskDetails, item);
            }
            else
            {
                await InsertTaskAssignmentAsync(taskDetails, item);
            }
        }
    }
    private void UpdateTaskAssignment(
    TaskAssignTab existingTask,
    TaskDetailsVM taskDetails,
    AssignTaskVM item)
    {
        existingTask.TaskDescription = item.TaskName!;
        existingTask.StartDate = item.StartDate!.Value;
        existingTask.EndDate = item.EndDate!.Value;
        existingTask.AssignedDate = taskDetails.AssignedDate;
        existingTask.MenusetupTabId = taskDetails.MenuId;

        existingTask.ModifiedBy = taskDetails.AssignedBy;
        existingTask.ModifiedDate = DateTime.Now;
    }
    private async Task InsertTaskAssignmentAsync(
    TaskDetailsVM taskDetails,
    AssignTaskVM item)
    {
        var newTask = new TaskAssignTab
        {
            TaskReferenceNumber = taskDetails.TaskReferenceNumber,

            StaffTabId = item.StaffId,
            MenusetupTabId = taskDetails.MenuId,

            TaskDescription = item.TaskName!,
            AssignedDate = taskDetails.AssignedDate,

            StartDate = item.StartDate!.Value,
            EndDate = item.EndDate!.Value,

            AssignedBy = taskDetails.AssignedBy,

            AcceptTask = false,
            Completed = false,
            TaskStatus = true
        };

        await _context.TaskAssignTab.AddAsync(newTask);
    }
    private ResponseVM Failed(string message)
    {
        return new ResponseVM
        {
            Status = "Error",
            StatusDescription = message
        };
    }

    public async Task<List<TasksAssignedToStaffVM>> GetTasksAssignedToStaffByIdAsync(int? staffId)
    {
        List<TasksAssignedToStaffVM> AssignedTasksList = [];

        try
        {
            AssignedTasksList = await _context.TaskAssignTab
            .Where(i => i.StaffTabId == staffId)
                .AsNoTracking()
                .Select(g => new TasksAssignedToStaffVM
                {
                    TaskReferenceNumber = g.TaskReferenceNumber,
                    AssignedDate = g.AssignedDate,
                    AssignedBy = g.AssignedBy ?? "not found",

                    TaskDescription = g.TaskDescription,
                    StartDate = g.StartDate,
                    EndDate = g.EndDate,
                    AcceptTask = g.AcceptTask,
                    CommentObservation = g.CommentObservation,
                    Completed = g.Completed,
                    TaskStatus = g.TaskStatus,
                    ModifiedBy = g.ModifiedBy,
                    ModifiedDate = g.ModifiedDate,

                    SystemTypeId = g.MenusetupTab.MainMenu.ModuleSetup.SystemTypeTabId,
                    SystemType = g.MenusetupTab.MainMenu.ModuleSetup.SystemTypeTab.Description,

                    ModuleSetup = g.MenusetupTab.MainMenu.ModuleSetup.Description,
                    ModuleSetupId = g.MenusetupTab.MainMenu.ModuleSetupId,

                    MainMenuId = g.MenusetupTab.MainMenuId,
                    MainMenu = g.MenusetupTab.MainMenu.Description,

                    MenuId = g.MenusetupTab.Id,
                    MenuName = g.MenusetupTab.MenuName,
                })
                .ToListAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            AssignedTasksList = [];
        }
        return AssignedTasksList;
    }
    public async Task<ResponseVM?> SaveUpdatedTaskByUserIdAsync(
        int? staffId, TasksAssignedToStaffVM taskDetails)
    {
        try
        {
            var dbTask = await _context.TaskAssignTab.FirstOrDefaultAsync(
                i => i.StaffTabId == staffId &&
                i.TaskReferenceNumber == taskDetails.TaskReferenceNumber);
            dbTask.AcceptTask = taskDetails.AcceptTask;
            dbTask.CommentObservation = taskDetails.CommentObservation ?? "";
            if (taskDetails.Completed)
            {
                dbTask.Completed = taskDetails.Completed;
            }

            _context.TaskAssignTab.Update(dbTask);
            int success = await _context.SaveChangesAsync();

            return new ResponseVM
            {
                Status = success > 0 ? "Success" : "Failed",
                StatusDescription = success > 0 ? "Task update successful" : "Task update failed"
            };
        }
        catch (Exception ex)
        {
            return new ResponseVM
            {
                Status = "Error",
                StatusDescription = $"Task not updated: {ex.Message}"
            };
        }
    }
}
