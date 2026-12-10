using TutorDesk.Api.Models;

namespace TutorDesk.Api.Data;

public class InMemoryLessonRepository : ILessonRepository
{
    private readonly List<Lesson> _lessons = new();

    private int _nextId = 1;
    private readonly object _lock = new();

    public IReadOnlyList<Lesson> GetLessonsByStudentId(int studentId)
    {
        lock (_lock)
        {
            return _lessons.Where(x => x.StudentId == studentId).OrderByDescending(x => x.StartsAt).ToList();
        }
    }

    public void Add(Lesson lesson)
    {
        lock (_lock)
        {
            lesson.Id = _nextId++;
            lesson.CreatedAt = DateTime.UtcNow;
            _lessons.Add(lesson);
        }
    }
}