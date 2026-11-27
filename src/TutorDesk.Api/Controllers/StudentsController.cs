using TutorDesk.Api.Data;
using TutorDesk.Api.Models;
using Microsoft.AspNetCore.Mvc;
using TutorDesk.Api.Dtos;

namespace TutorDesk.Api.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _students;

    // DI passes the registered repository here
    public StudentsController(IStudentRepository students)
    {
        _students = students;
    }

    [HttpGet("{id}")]
    public ActionResult<Student> GetById(int id)
    {
        var student = _students.GetById(id);
        if (student == null)
            return NotFound();
        return Ok(student);
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<Student>> GetActive()
    {
        return Ok(_students.GetActive());
    }

    [HttpPost]
    public ActionResult<Student> Create(CreateStudentRequest request)
    {
        var student = new Student
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Goal = request.Goal,
            HourlyRate = request.HourlyRate,
            Grade = request.Grade,
            GoalDetails = request.GoalDetails,
            Phone = request.Phone,
            ParentName = request.ParentName,
            ParentPhone = request.ParentPhone,
            Notes = request.Notes
        };
        _students.Add(student);

        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }
}