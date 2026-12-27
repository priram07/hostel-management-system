using HostelAPI.Data;
using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext dbContext;

        public StudentService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Student> GetAll()
        {
            return this.dbContext.Students.OrderBy(x => x.Name).ToList();
        }

        public Student? GetById(int id)
        {
            return this.dbContext.Students.FirstOrDefault(x => x.Id == id);
        }

        public ServiceResult AddStudent(Student student)
        {
            if (this.dbContext.Students.Any(x => x.Email == student.Email))
                return ServiceResult.Fail("A student with this email already exists");

            try
            {
                this.dbContext.Add(student);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Student was not saved"); }
        }

        public ServiceResult UpdateStudent(int id, Student student)
        {
            var data = GetById(id);
            if (data == null)
                return ServiceResult.Missing("Student not found");

            if (this.dbContext.Students.Any(x => x.Email == student.Email && x.Id != id))
                return ServiceResult.Fail("A student with this email already exists");

            try
            {
                data.Name = student.Name;
                data.Email = student.Email;
                data.Phone = student.Phone;
                data.Department = student.Department;
                data.GuardianName = student.GuardianName;
                data.GuardianPhone = student.GuardianPhone;
                data.Address = student.Address;
                data.JoiningDate = student.JoiningDate;

                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Student was not updated"); }
        }

        public ServiceResult DeleteStudent(int id)
        {
            var data = GetById(id);
            if (data == null)
                return ServiceResult.Missing("Student not found");

            if (this.dbContext.Allocations.Any(x => x.StudentId == id)
                || this.dbContext.Payments.Any(x => x.StudentId == id)
                || this.dbContext.Complaints.Any(x => x.StudentId == id)
                || this.dbContext.Users.Any(x => x.StudentId == id))
                return ServiceResult.Fail("Cannot delete: this student has allocation, payment, complaint or login records");

            try
            {
                this.dbContext.Remove(data);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Student was not deleted"); }
        }
    }
}
