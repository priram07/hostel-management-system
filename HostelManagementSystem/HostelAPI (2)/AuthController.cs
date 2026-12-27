using AutoMapper;
using HostelAPI.DTOs;
using HostelAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;
        private readonly IMapper mapper;

        public AuthController(IAuthService authService, IMapper mapper)
        {
            this.authService = authService;
            this.mapper = mapper;
        }

        // Returns the user's role (and StudentId) so the website can store them in the session
        [HttpPost("login")]
        public IActionResult Login(LoginDTO login)
        {
            var user = this.authService.Login(login.Username, login.Password);
            if (user == null)
                return Unauthorized("Invalid username or password");

            return Ok(this.mapper.Map<UserReadDTO>(user));
        }
    }
}
