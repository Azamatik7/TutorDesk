using TutorDesk.Api.Models;

namespace TutorDesk.Api.Dtos;

public record CreateLessonRequest(
    DateTimeOffset StartsAt,
    int DurationMinutes,
    LessonFormat Format,
    string? Topic,
    string? Notes
);
