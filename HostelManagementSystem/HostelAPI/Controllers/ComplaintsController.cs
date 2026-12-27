using AutoMapper;
using HostelAPI.DTOs;
using HostelAPI.Models;
using HostelAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplaintsController : ApiBaseController
    {
        private readonly IComplaintService complaintService;
        private readonly IMapper mapper;

        public ComplaintsController(IComplaintService complaintService, IMapper mapper)
        {
            this.complaintService = complaintService;
            this.mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(this.mapper.Map<List<ComplaintReadDTO>>(this.complaintService.GetAll()));
        }

        // For the student portal: "My Complaints"
        [HttpGet("student/{studentId:int}")]
        public IActionResult GetByStudent(int studentId)
        {
            return Ok(this.mapper.Map<List<ComplaintReadDTO>>(this.complaintService.GetByStudent(studentId)));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var complaint = this.complaintService.GetById(id);
            if (complaint == null)
                return NotFound("Complaint not found");

            return Ok(this.mapper.Map<ComplaintReadDTO>(complaint));
        }

        [HttpPost]
        public IActionResult Create(ComplaintCreateDTO dto)
        {
            var complaint = this.mapper.Map<Complaint>(dto);
            var result = this.complaintService.AddComplaint(complaint);
            if (!result.Success)
                return Fail(result);

            var saved = this.complaintService.GetById(complaint.Id);
            return CreatedAtAction(nameof(GetById), new { id = complaint.Id }, this.mapper.Map<ComplaintReadDTO>(saved));
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, ComplaintUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("Id in the URL and body do not match");

            var result = this.complaintService.UpdateComplaint(id, this.mapper.Map<Complaint>(dto));
            return result.Success ? NoContent() : Fail(result);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var result = this.complaintService.DeleteComplaint(id);
            return result.Success ? NoContent() : Fail(result);
        }
    }
}
