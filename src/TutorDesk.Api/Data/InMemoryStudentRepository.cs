using TutorDesk.Api.Models;

namespace TutorDesk.Api.Data;

public class InMemoryStudentRepository : IStudentRepository
{
    private readonly List<Student> _students = new();
    private int _nextId = 1;
    private readonly object _lock = new();



    public IReadOnlyList<Student> GetAll()
    {
        lock (_lock)
        {
            return _students.ToList();
        }

    }
    public IReadOnlyList<Student> GetActive()
    {
        lock (_lock)
        {
            return _students.Where(x => x.ArchivedAt == null).ToList();
        }

    }

    public Student? GetById(int id)
    {
        lock (_lock)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }
    }

    public void Add(Student student)
    {
        lock (_lock)
        {
            student.Id = _nextId++;
            student.CreatedAt = DateTime.UtcNow;
            _students.Add(student);
        }
    }

    public bool Update(Student student)
    {
        lock (_lock)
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
    }
    public bool Archive(int id)
    {
        lock (_lock)
        {
            var student = GetById(id);
            if (student == null)
                return false;
            if (!student.IsArchived)
                student.ArchivedAt = DateTime.UtcNow;
            return true;
        }
    }
}