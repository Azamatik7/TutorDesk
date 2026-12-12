using Microsoft.AspNetCore.Mvc;
using TutorDesk.Api.Data;
using TutorDesk.Api.Dtos;
using TutorDesk.Api.Models;

namespace TutorDesk.Api.Controllers;

[ApiController]
[Route("api/students/{studentId}/lessons")]
public class LessonsController : ControllerBase
{
    private readonly ILessonRepository _lessons;
    private readonly IStudentRepository _students;

    public LessonsController(ILessonRepository lessons, IStudentRepository students)
    {
        _lessons = lessons;
        _students = students;
    }

    [HttpGet]
    public ActionResult<IReadOnlyList<Lesson>> GetByStudent(int studentId)
    {
        var student = _students.GetById(studentId);
        if (student == null)
        {
            return NotFound();
        }

        return _lessons.GetLessonsByStudentId(studentId).ToList();
    }

    [HttpPost]
    public ActionResult<Lesson> Create(int studentId, CreateLessonRequest request)
    {
        if (request.DurationMinutes <= 0)
        {
            return BadRequest("Длительность занятия должна быть больше нуля");
        }

        var student = _students.GetById(studentId);
        if (student == null)
        {
            return NotFound();
        }

        if (student.IsArchived)
        {
            return Conflict("Ученик находится в архиве");
        }

        var lesson = new Lesson
        {
            StudentId = student.Id,
            StartsAt = request.StartsAt.ToUniversalTime(),
            EndsAt = request.StartsAt.AddMinutes(request.DurationMinutes).ToUniversalTime(),
            Format = request.Format,
            Status = LessonStatus.Запланировано,
            Price = Math.Round(student.HourlyRate * request.DurationMinutes / 60, 2, MidpointRounding.AwayFromZero),
            Topic = request.Topic,
            Notes = request.Notes,
        };
        _lessons.Add(lesson);
        return CreatedAtAction(nameof(GetByStudent), new { studentId }, lesson);
    }
    [HttpPost("/api/lessons/{id}/complete")]
    public IActionResult Complete(int id)
    {
        var lesson = _lessons.GetById(id);
        if (lesson == null)
        {
            return NotFound();
        }
        if (!_lessons.TryChangeStatus(lesson.Id, LessonStatus.Запланировано, LessonStatus.Проведено))
        {
            return Conflict("Статус урока некорректен");
        }
        return NoContent();
    }

    [HttpPost("/api/lessons/{id}/cancel")]
    public IActionResult Cancel(int id)
    {
        var lesson = _lessons.GetById(id);
        if (lesson == null)
        {
            return NotFound();
        }
        if (!_lessons.TryChangeStatus(lesson.Id, LessonStatus.Запланировано, LessonStatus.Отменено))
        {
            return Conflict("Статус урока некорректен");
        }
        return NoContent();
    }
    [HttpGet("/api/lessons")]
    public ActionResult<IReadOnlyList<Lesson>> GetSchedule(DateTimeOffset? from, DateTimeOffset? to)
    {
        if (from == null)
        {
            from = DateTimeOffset.UtcNow;
        }
        if (to == null)
        {
            to = from.Value.AddDays(7);
        }
        if (to <= from)
        {
            return BadRequest("Диапазон введён некорректно");
        }
        return _lessons.GetInRange(from.Value, to.Value).ToList();
    }
}