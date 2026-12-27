using AutoMapper;
using HostelAPI.DTOs;
using HostelAPI.Models;
using HostelAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoticesController : ApiBaseController
    {
        private readonly INoticeService noticeService;
        private readonly IMapper mapper;

        public NoticesController(INoticeService noticeService, IMapper mapper)
        {
            this.noticeService = noticeService;
            this.mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(this.mapper.Map<List<NoticeReadDTO>>(this.noticeService.GetAll()));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var notice = this.noticeService.GetById(id);
            if (notice == null)
                return NotFound("Notice not found");

            return Ok(this.mapper.Map<NoticeReadDTO>(notice));
        }

        [HttpPost]
        public IActionResult Create(NoticeCreateDTO dto)
        {
            var notice = this.mapper.Map<Notice>(dto);
            var result = this.noticeService.AddNotice(notice);
            if (!result.Success)
                return Fail(result);

            return CreatedAtAction(nameof(GetById), new { id = notice.Id }, this.mapper.Map<NoticeReadDTO>(notice));
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, NoticeUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("Id in the URL and body do not match");

            var result = this.noticeService.UpdateNotice(id, this.mapper.Map<Notice>(dto));
            return result.Success ? NoContent() : Fail(result);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var result = this.noticeService.DeleteNotice(id);
            return result.Success ? NoContent() : Fail(result);
        }
    }
}
