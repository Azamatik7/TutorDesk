using TutorDesk.Api.Models;

namespace TutorDesk.Api.Data;

public class InMemoryStudentRepository : IStudentRepository
{
    private readonly List<Student> _students = new();
    private int _nextId = 1;

    public IReadOnlyList<Student> GetAll()
    {
        return _students.ToList();
    }
    public IReadOnlyList<Student> GetActive()
    {
        return _students.Where(x => x.ArchivedAt == null).ToList();
    }

    public Student? GetById(int id)
    {
        return _students.FirstOrDefault(s => s.Id == id);
    }

    public void Add(Student student)
    {
        student.Id = _nextId++;
        student.CreatedAt = DateTime.UtcNow;
        _students.Add(student);
    }

    public bool Update(Student student)
    {
        var index = _students.FindIndex(s => s.Id == student.Id);
        if (index == -1)
            return false;
        
        var existing = _students[index];
        _students[index] = student;
        _students[index].CreatedAt = existing.CreatedAt;
        _students[index].ArchivedAt = existing.ArchivedAt;
        return true;
    }
    public bool Archive(int id)
    {
        var student = GetById(id);
        if (student == null)
            return false;
        student.ArchivedAt = DateTime.UtcNow;
        return true;
    }
}