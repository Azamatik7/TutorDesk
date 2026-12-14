using Microsoft.AspNetCore.Mvc;
using TutorDesk.Api.Data;
using TutorDesk.Api.Dtos;
using TutorDesk.Api.Models;

namespace TutorDesk.Api.Controllers;

[ApiController]
[Route("api/lessons/{lessonId}/homeworks")]
public class HomeworkController : ControllerBase
{
    private readonly IHomeworkRepository _homeworks;
    private readonly ILessonRepository _lessons;

    public HomeworkController(IHomeworkRepository homework, ILessonRepository lessons)
    {
        _homeworks = homework;
        _lessons = lessons;
    }
    [HttpGet]
    public ActionResult<IReadOnlyList<Homework>> GetByLesson(int lessonId)
    {
        var lesson = _lessons.GetById(lessonId);
        if (lesson == null)
        {
            return NotFound();
        }
        return _homeworks.GetHomeworksByLessonId(lessonId).ToList();
    }

    [HttpPost]
    public ActionResult<Homework> Create(int lessonId, CreateHomeworkRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Assignment))
        {
            return BadRequest("Задание не может быть пустым");
        }

        var lesson = _lessons.GetById(lessonId);
        if (lesson == null)
        {
            return NotFound();
        }

        if (lesson.Status == LessonStatus.Отменено || lesson.Status == LessonStatus.Перенесено)
        {
            return Conflict("Нельзя задать домашку к отменённому или перенесённому занятию");
        }

        var homework = new Homework
        {
            LessonId = lesson.Id,
            Assignment = request.Assignment.Trim(),
            DueOn = request.DueOn,
        };
        _homeworks.Add(homework);
        return CreatedAtAction(nameof(GetByLesson), new { lessonId }, homework);
    }
    
    [HttpPost("/api/homeworks/{id}/done")]
    public IActionResult MarkDone(int id)
    {
        var marked = _homeworks.MarkDone(id);

        if (!marked)
            return NotFound();
        return NoContent();
    }
}