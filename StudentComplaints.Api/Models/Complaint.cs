namespace StudentComplaints.Api.Models;

public enum ComplaintStatus { New, InProgress, Resolved }

public class Complaint
{
    public int Id { get; set; }
    public string StudentName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public ComplaintStatus Status { get; set; } = ComplaintStatus.New;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}