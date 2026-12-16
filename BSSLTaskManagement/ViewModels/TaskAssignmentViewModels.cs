namespace BSSLTaskManagement.ViewModels;

public class TaskAssignmentViewModels
{
    public class TaskDetailsVM
    {
        public int? SystemId { get; set; }
        public int? ModuleId { get; set; }
        public int? MainMenuId { get; set; }
        public int? MenuId { get; set; }
        public DateTime AssignedDate { get; set; } = DateTime.Now;
        public string TaskReferenceNumber { get; set; } = string.Empty;
        public string AssignedBy { get; set; } = string.Empty;
        public List<AssignTaskVM> TaskAssignList { get; set; } = [];
    }
    public class AssignTaskVM
    {
        public int? StaffId { get; set; }
        public string? StaffCode { get; set; }
        public string? StaffName { get; set; }
        public string? TaskName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
    public class TasksAssignedToStaffVM
    {
        public int? SystemTypeId { get; set; }
        public string? SystemType { get; set; }
        public int? ModuleSetupId { get; set; }
        public string? ModuleSetup { get; set; }
        public int? MainMenuId { get; set; }
        public string? MainMenu { get; set; }
        public int? MenuId { get; set; }
        public string? MenuName { get; set; }
        public DateTime AssignedDate { get; set; } = DateTime.Now;
        public string TaskReferenceNumber { get; set; } = string.Empty;
        public string AssignedBy { get; set; } = string.Empty;
        public string? TaskName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string TaskDescription { get; set; } = string.Empty;
        public bool AcceptTask { get; set; }
        public string? CommentObservation { get; set; }
        public bool Completed { get; set; }
        public bool TaskStatus { get; set; }
        public string ModifiedBy { get; set; } = string.Empty;
        public DateTime? ModifiedDate { get; set; }
    }
}
