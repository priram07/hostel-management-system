using AutoMapper;
using HostelAPI.DTOs;
using HostelAPI.Models;
using HostelAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ApiBaseController
    {
        private readonly IUserService userService;
        private readonly IMapper mapper;

        public UsersController(IUserService userService, IMapper mapper)
        {
            this.userService = userService;
            this.mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(this.mapper.Map<List<UserReadDTO>>(this.userService.GetAll()));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var user = this.userService.GetById(id);
            if (user == null)
                return NotFound("User not found");

            return Ok(this.mapper.Map<UserReadDTO>(user));
        }

        [HttpPost]
        public IActionResult Create(UserCreateDTO dto)
        {
            var user = this.mapper.Map<User>(dto);
            var result = this.userService.AddUser(user, dto.Password);
            if (!result.Success)
                return Fail(result);

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, this.mapper.Map<UserReadDTO>(user));
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, UserUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("Id in the URL and body do not match");

            var result = this.userService.UpdateUser(id, this.mapper.Map<User>(dto), dto.NewPassword);
            return result.Success ? NoContent() : Fail(result);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var result = this.userService.DeleteUser(id);
            return result.Success ? NoContent() : Fail(result);
        }
    }
}
