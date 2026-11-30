using TutorDesk.Api.Models;

namespace TutorDesk.Api.Data;

public class InMemoryPaymentRepository : IPaymentRepository
{
    private readonly List<Payment> _payments = new();

    private int _nextId = 1;
    private readonly object _lock = new();
    public IReadOnlyList<Payment> GetPaymentsByStudentId(int studentId)
    {
        lock (_lock)
        {
            var _studentPayments = _payments.Where(x => x.StudentId == studentId).ToList();
            return _studentPayments;
        }

    }
    public void Add(Payment payment)
    {

        lock (_lock)
        {
            payment.Id = _nextId++;
            payment.CreatedAt = DateTime.UtcNow;
            _payments.Add(payment);
        }
    }
}