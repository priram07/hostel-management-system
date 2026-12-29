using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public interface IUserService
    {
        List<User> GetAll();

        User? GetById(int id);

        ServiceResult AddUser(User user, string password);

        ServiceResult UpdateUser(int id, User user, string? newPassword);

        ServiceResult DeleteUser(int id);
    }
}
