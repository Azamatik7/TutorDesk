namespace TutorDesk.Api.Models;

public class Homework
{
    public int Id { get; set; }
    public int LessonId { get; set; }

    public  string Assignment { get; set; } = string.Empty;  // обязательная строка: вспомни, как сделано FirstName в Student
    public DateOnly? DueOn { get; set; }          // date и может быть NULL
    public bool IsDone { get; set; }
    public string? TutorComment { get; set; }

    public DateTime CreatedAt { get; set; }
}