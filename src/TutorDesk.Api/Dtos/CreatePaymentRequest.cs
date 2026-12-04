namespace TutorDesk.Api.Dtos;

public record CreatePaymentRequest(
    decimal Amount,
    DateOnly PaidOn,
    string? Comment
);