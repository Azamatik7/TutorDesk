namespace TutorDesk.Api.Models;

public class Payment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public decimal Amount { get; set; }
    public DateOnly PaidOn { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}