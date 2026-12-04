using TutorDesk.Api.Models;
namespace TutorDesk.Api.Data;
public interface IPaymentRepository
{
    IReadOnlyList<Payment> GetPaymentsByStudentId(int studentId);
    void Add(Payment payment);
}