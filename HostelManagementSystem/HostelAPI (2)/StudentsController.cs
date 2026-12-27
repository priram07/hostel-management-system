using AutoMapper;
using HostelAPI.DTOs;
using HostelAPI.Models;
using HostelAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ApiBaseController
    {
        private readonly IStudentService studentService;
        private readonly IMapper mapper;

        public StudentsController(IStudentService studentService, IMapper mapper)
        {
            this.studentService = studentService;
            this.mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(this.mapper.Map<List<StudentReadDTO>>(this.studentService.GetAll()));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var student = this.studentService.GetById(id);
            if (student == null)
                return NotFound("Student not found");

            return Ok(this.mapper.Map<StudentReadDTO>(student));
        }

        [HttpPost]
        public IActionResult Create(StudentCreateDTO dto)
        {
            var student = this.mapper.Map<Student>(dto);
            var result = this.studentService.AddStudent(student);
            if (!result.Success)
                return Fail(result);

            return CreatedAtAction(nameof(GetById), new { id = student.Id }, this.mapper.Map<StudentReadDTO>(student));
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, StudentUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("Id in the URL and body do not match");

            var result = this.studentService.UpdateStudent(id, this.mapper.Map<Student>(dto));
            return result.Success ? NoContent() : Fail(result);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var result = this.studentService.DeleteStudent(id);
            return result.Success ? NoContent() : Fail(result);
        }
    }
}
