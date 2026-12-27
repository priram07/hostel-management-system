using HostelAPI.Data;
using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public class UserService : IUserService
    {
        private readonly AppDbContext dbContext;

        public UserService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<User> GetAll()
        {
            return this.dbContext.Users.OrderBy(x => x.Username).ToList();
        }

        public User? GetById(int id)
        {
            return this.dbContext.Users.FirstOrDefault(x => x.Id == id);
        }

        // A Student login must be linked to one student, other roles must not be
        private ServiceResult CheckStudentLink(User user, int? ignoreUserId)
        {
            if (user.Role != "Student")
            {
                user.StudentId = null;
                return ServiceResult.Ok();
            }

            if (user.StudentId == null)
                return ServiceResult.Fail("A Student login must be linked to a student");

            if (!this.dbContext.Students.Any(x => x.Id == user.StudentId))
                return ServiceResult.Fail("Student not found");

            if (this.dbContext.Users.Any(x => x.StudentId == user.StudentId && x.Id != ignoreUserId))
                return ServiceResult.Fail("This student already has a login");

            return ServiceResult.Ok();
        }

        public ServiceResult AddUser(User user, string password)
        {
            if (this.dbContext.Users.Any(x => x.Username == user.Username))
                return ServiceResult.Fail("Username already exists");

            var link = CheckStudentLink(user, null);
            if (!link.Success)
                return link;

            try
            {
                user.PasswordHash = PasswordHelper.Hash(password);
                this.dbContext.Add(user);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("User was not saved"); }
        }

        public ServiceResult UpdateUser(int id, User user, string? newPassword)
        {
            var data = GetById(id);
            if (data == null)
                return ServiceResult.Missing("User not found");

            var link = CheckStudentLink(user, id);
            if (!link.Success)
                return link;

            if (data.Role == "Admin" && user.Role != "Admin" && !this.dbContext.Users.Any(x => x.Role == "Admin" && x.Id != id))
                return ServiceResult.Fail("Cannot change the role of the last Admin");

            try
            {
                data.Role = user.Role;
                data.StudentId = user.StudentId;
                if (!string.IsNullOrWhiteSpace(newPassword))
                    data.PasswordHash = PasswordHelper.Hash(newPassword);

                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("User was not updated"); }
        }

        public ServiceResult DeleteUser(int id)
        {
            var data = GetById(id);
            if (data == null)
                return ServiceResult.Missing("User not found");

            if (data.Role == "Admin" && !this.dbContext.Users.Any(x => x.Role == "Admin" && x.Id != id))
                return ServiceResult.Fail("Cannot delete the last Admin");

            try
            {
                this.dbContext.Remove(data);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("User was not deleted"); }
        }
    }
}
