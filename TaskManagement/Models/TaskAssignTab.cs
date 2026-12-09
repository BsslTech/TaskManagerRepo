
using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Models;

public class TaskAssignTab
{
    public int Id { get; set; }
    [Required (ErrorMessage = "Task Reference Number is required")]

    public string TaskReferenceNumber { get; set; } = string.Empty;

    public int? StaffTabId { get; set; }

    public int? MenusetupTabId { get; set; }
    [Required (ErrorMessage = "Task Description is required")]

    public string TaskDescription { get; set; } = string.Empty;

    public DateTime AssignedDate { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool AcceptTask { get; set; }

    public string? CommentObservation { get; set; }

    public bool Completed { get; set; }

    public bool TaskStatus { get; set; }

    public string AssignedBy { get; set; } = string.Empty;
    public string ModifiedBy { get; set; } = string.Empty;
    public DateTime? ModifiedDate { get; set; }

    public MenusetupTab? MenusetupTab { get; set; }

    public StaffTab? StaffTab { get; set; }

}
