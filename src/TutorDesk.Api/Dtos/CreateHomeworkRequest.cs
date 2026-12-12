namespace TutorDesk.Api.Dtos;

public record CreateHomeworkRequest(
    string Assignment,
    DateOnly? DueOn
);