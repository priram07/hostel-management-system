using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public interface IStudentService
    {
        List<Student> GetAll();

        Student? GetById(int id);

        ServiceResult AddStudent(Student student);

        ServiceResult UpdateStudent(int id, Student student);

        ServiceResult DeleteStudent(int id);
    }
}
