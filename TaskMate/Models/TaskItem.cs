
namespace TaskMate.Models;

public class TaskItem
{
    public int TaskId { get; set; }
    public string Title { get; set; } = "";
    public string Category { get; set; } = "Uncategorized";
    public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = "Pending";
    public DateTime? DueDate { get; set; }
}
