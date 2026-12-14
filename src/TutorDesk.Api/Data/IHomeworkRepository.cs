using TutorDesk.Api.Models;

namespace TutorDesk.Api.Data;

public interface IHomeworkRepository
{
    IReadOnlyList<Homework> GetHomeworksByLessonId(int lessonId);
    void Add(Homework homework);
    bool MarkDone(int id);
}