using MVC_WebApp.Models;

namespace MVC_WebApp.Services;

public interface IStudentStore
{
    IReadOnlyList<Student> GetAll();
    Student? Find(int id);
    void Add(Student student);
}
