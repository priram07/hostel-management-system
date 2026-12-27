using HostelAPI.Data;
using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext dbContext;

        public AuthService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public User? Login(string username, string password)
        {
            var user = this.dbContext.Users.FirstOrDefault(x => x.Username == username);
            if (user == null)
                return null;

            if (user.PasswordHash != PasswordHelper.Hash(password))
                return null;

            return user;
        }
    }
}
