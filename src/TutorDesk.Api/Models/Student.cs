namespace TutorDesk.Api.Models;

public class Student
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }

    public int? Grade { get; set; }
    public StudentGoal Goal { get; set; }
    public string? GoalDetails { get; set; }
    public decimal HourlyRate { get; set; }
    public string? Phone { get; set; }
    public string? ParentName { get; set; }
    public string? ParentPhone { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ArchivedAt { get; set; }
    public bool IsArchived => ArchivedAt != null;
}