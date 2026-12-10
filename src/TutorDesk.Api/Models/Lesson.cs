namespace TutorDesk.Api.Models;

public class Lesson
{
    public int Id { get; set; }
    public int StudentId { get; set; }

    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset EndsAt { get; set; }

    public LessonFormat Format { get; set; }
    public LessonStatus Status { get; set; }

    public decimal Price { get; set; }
    public string? Topic { get; set; }
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
}