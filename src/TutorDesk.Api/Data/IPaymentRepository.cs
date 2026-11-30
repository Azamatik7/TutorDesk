using TutorDesk.Api.Models;
namespace TutorDesk.Api.Data;
public interface IPaymentRepository
{
    IReadOnlyList<Payment> GetPaymentsByStudentId(int studentId);   // оплаты одного ученика
    void Add(Payment payment);
}