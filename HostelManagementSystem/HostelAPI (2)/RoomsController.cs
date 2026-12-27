using AutoMapper;
using HostelAPI.DTOs;
using HostelAPI.Models;
using HostelAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ApiBaseController
    {
        private readonly IRoomService roomService;
        private readonly IMapper mapper;

        public RoomsController(IRoomService roomService, IMapper mapper)
        {
            this.roomService = roomService;
            this.mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(this.mapper.Map<List<RoomReadDTO>>(this.roomService.GetAll()));
        }

        // Rooms that still have a free bed (for the allocation form)
        [HttpGet("available")]
        public IActionResult GetAvailable()
        {
            return Ok(this.mapper.Map<List<RoomReadDTO>>(this.roomService.GetAvailable()));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var room = this.roomService.GetById(id);
            if (room == null)
                return NotFound("Room not found");

            return Ok(this.mapper.Map<RoomReadDTO>(room));
        }

        [HttpPost]
        public IActionResult Create(RoomCreateDTO dto)
        {
            var room = this.mapper.Map<Room>(dto);
            var result = this.roomService.AddRoom(room);
            if (!result.Success)
                return Fail(result);

            return CreatedAtAction(nameof(GetById), new { id = room.Id }, this.mapper.Map<RoomReadDTO>(room));
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, RoomUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("Id in the URL and body do not match");

            var result = this.roomService.UpdateRoom(id, this.mapper.Map<Room>(dto));
            return result.Success ? NoContent() : Fail(result);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var result = this.roomService.DeleteRoom(id);
            return result.Success ? NoContent() : Fail(result);
        }
    }
}
