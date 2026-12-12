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

    public bool TryChangeStatus(int id, LessonStatus from, LessonStatus to)
    {
        lock (_lock)
        {
            var lesson = _lessons.FirstOrDefault(x => x.Id == id);
            if (lesson == null)
            {
                return false;
            }

            if(lesson.Status != from)
            {
                return false;
            }
            lesson.Status = to;
            return true;
        }
    }

    public Lesson? GetById(int id)
    {
        lock (_lock)
        {
            return _lessons.FirstOrDefault(x => x.Id == id);
        }
    }
    public IReadOnlyList<Lesson> GetInRange(DateTimeOffset from, DateTimeOffset to)
    {
        lock (_lock)
        {
            return _lessons.Where(x => from <= x.StartsAt && x.StartsAt < to).OrderBy(x => x.StartsAt).ToList();
        }

    }
}