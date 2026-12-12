using TutorDesk.Api.Models;

namespace TutorDesk.Api.Data;

public interface ILessonRepository
{
    IReadOnlyList<Lesson> GetLessonsByStudentId(int studentId);
    void Add(Lesson lesson);
    Lesson? GetById(int id);
    bool TryChangeStatus(int id, LessonStatus from, LessonStatus to);
    IReadOnlyList<Lesson> GetInRange(DateTimeOffset from, DateTimeOffset to);
}