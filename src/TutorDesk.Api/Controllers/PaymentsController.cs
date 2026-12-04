using Microsoft.AspNetCore.Mvc;
using TutorDesk.Api.Data;
using TutorDesk.Api.Dtos;
using TutorDesk.Api.Models;

namespace TutorDesk.Api.Controllers;

[ApiController]
[Route("api/students/{studentId}/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IStudentRepository _students;
    private readonly IPaymentRepository _payments;

    public PaymentsController(IStudentRepository students, IPaymentRepository payments)
    {
        _students = students;
        _payments = payments;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<Payment>> GetByStudent(int studentId)
    {

        var student = _students.GetById(studentId);
        if (student == null)
        {
            return NotFound();
        }
        return _payments.GetPaymentsByStudentId(studentId).ToList();
    }

    [HttpPost]
    public ActionResult<Payment> Create(int studentId, CreatePaymentRequest request)
    {
        var student = _students.GetById(studentId);
        if (student == null)
        {
            return NotFound();
        }
        var payment = new Payment
        {
            StudentId = student.Id,
            Amount = request.Amount,
            PaidOn = request.PaidOn,
            Comment = request.Comment,
        };
        _payments.Add(payment);
        return CreatedAtAction(nameof(GetByStudent), new { studentId }, payment);
    }
}