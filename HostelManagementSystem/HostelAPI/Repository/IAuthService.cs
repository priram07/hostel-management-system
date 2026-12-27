using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public interface IAuthService
    {
        User? Login(string username, string password);
    }
}
