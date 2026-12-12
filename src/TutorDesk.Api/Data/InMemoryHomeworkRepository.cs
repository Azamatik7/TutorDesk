using TutorDesk.Api.Models;

namespace TutorDesk.Api.Data;

public class InMemoryHomeworkRepository : IHomeworkRepository
{
    private readonly List<Homework> _homeworks = new();

    private int _nextId = 1;
    private readonly object _lock = new();

    public IReadOnlyList<Homework> GetHomeworksByLessonId(int lessonId)
    {
        lock (_lock)
        {
            return _homeworks.Where(x => x.LessonId == lessonId).OrderBy(x => x.CreatedAt).ToList();
        }

    }
    public void Add(Homework homework)
    {
        lock (_lock)
        {
            homework.Id = _nextId++;
            homework.CreatedAt = DateTime.UtcNow;
            _homeworks.Add(homework);
        }
    }

}