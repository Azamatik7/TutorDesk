using TutorDesk.Api.Models;

namespace TutorDesk.Api.Data;

public interface ILessonRepository
{
    IReadOnlyList<Lesson> GetLessonsByStudentId(int studentId);
    void Add(Lesson lesson);
}