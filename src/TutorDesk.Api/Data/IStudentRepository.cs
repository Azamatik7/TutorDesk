using TutorDesk.Api.Models;
namespace TutorDesk.Api.Data;
public interface IStudentRepository
{
    IReadOnlyList<Student> GetAll();
    IReadOnlyList<Student> GetActive();
    Student? GetById(int id);
    void Add(Student student);
    bool Update(Student student);  
    bool Archive(int id);     
}