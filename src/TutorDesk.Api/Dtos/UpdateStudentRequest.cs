using TutorDesk.Api.Models;   // for StudentGoal

namespace TutorDesk.Api.Dtos;

public record UpdateStudentRequest(
    string FirstName,
    string? LastName,
    decimal HourlyRate,
    int? Grade,
    string? GoalDetails,
    string? Phone,
    string? ParentName,
    string? ParentPhone,
    string? Notes,
    StudentGoal Goal
);