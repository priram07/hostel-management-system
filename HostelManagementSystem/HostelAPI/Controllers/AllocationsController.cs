using AutoMapper;
using HostelAPI.DTOs;
using HostelAPI.Models;
using HostelAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AllocationsController : ApiBaseController
    {
        private readonly IAllocationService allocationService;
        private readonly IMapper mapper;

        public AllocationsController(IAllocationService allocationService, IMapper mapper)
        {
            this.allocationService = allocationService;
            this.mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(this.mapper.Map<List<AllocationReadDTO>>(this.allocationService.GetAll()));
        }

        // For the student portal: "My Room"
        [HttpGet("student/{studentId:int}")]
        public IActionResult GetByStudent(int studentId)
        {
            return Ok(this.mapper.Map<List<AllocationReadDTO>>(this.allocationService.GetByStudent(studentId)));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var allocation = this.allocationService.GetById(id);
            if (allocation == null)
                return NotFound("Allocation not found");

            return Ok(this.mapper.Map<AllocationReadDTO>(allocation));
        }

        [HttpPost]
        public IActionResult Create(AllocationCreateDTO dto)
        {
            var allocation = this.mapper.Map<Allocation>(dto);
            var result = this.allocationService.AddAllocation(allocation);
            if (!result.Success)
                return Fail(result);

            var saved = this.allocationService.GetById(allocation.Id);
            return CreatedAtAction(nameof(GetById), new { id = allocation.Id }, this.mapper.Map<AllocationReadDTO>(saved));
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, AllocationUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("Id in the URL and body do not match");

            var result = this.allocationService.UpdateAllocation(id, this.mapper.Map<Allocation>(dto));
            return result.Success ? NoContent() : Fail(result);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var result = this.allocationService.DeleteAllocation(id);
            return result.Success ? NoContent() : Fail(result);
        }
    }
}
