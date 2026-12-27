using AutoMapper;
using HostelWeb.DTOs;
using HostelWeb.Filters;
using HostelWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HostelWeb.Controllers
{
    [CustomAuthorize("Admin", "Warden")]
    public class AllocationController : Controller
    {
        private readonly ApiService _api;
        private readonly IMapper _mapper;

        public AllocationController(ApiService api, IMapper mapper)
        {
            this._api = api;
            this._mapper = mapper;
        }

        // Dropdowns: all students, and rooms (only rooms with a free bed for a new allocation)
        private void LoadLists(bool onlyAvailableRooms)
        {
            var students = _api.Get<List<StudentReadDTO>>("Students") ?? new List<StudentReadDTO>();
            var rooms = _api.Get<List<RoomReadDTO>>(onlyAvailableRooms ? "Rooms/available" : "Rooms") ?? new List<RoomReadDTO>();

            ViewBag.Students = new SelectList(students.Select(s => new { s.Id, Text = s.Name + " (ID " + s.Id + ")" }), "Id", "Text");
            ViewBag.Rooms = new SelectList(rooms.Select(r => new { r.Id, Text = "Room " + r.RoomNo + " (" + r.Type + ", capacity " + r.Capacity + ")" }), "Id", "Text");
        }

        public IActionResult Index()
        {
            var list = _api.Get<List<AllocationReadDTO>>("Allocations") ?? new List<AllocationReadDTO>();
            return View(list);
        }

        public IActionResult Create()
        {
            LoadLists(true);
            return View(new AllocationCreateDTO { FromDate = DateTime.Today });
        }

        [HttpPost]
        public IActionResult Create(AllocationCreateDTO model)
        {
            if (!ModelState.IsValid)
            {
                LoadLists(true);
                return View(model);
            }

            var result = _api.Post("Allocations", model);
            if (result.Success)
            {
                TempData["Success"] = "Room allocated";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            LoadLists(true);
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var data = _api.Get<AllocationReadDTO>("Allocations/" + id);
            if (data == null)
                return NotFound();

            LoadLists(false);
            ViewBag.StudentName = data.StudentName;
            return View(_mapper.Map<AllocationUpdateDTO>(data));
        }

        [HttpPost]
        public IActionResult Edit(int id, AllocationUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                LoadLists(false);
                ViewBag.StudentName = _api.Get<AllocationReadDTO>("Allocations/" + id)?.StudentName;
                return View(model);
            }

            var result = _api.Put("Allocations/" + id, model);
            if (result.Success)
            {
                TempData["Success"] = "Allocation updated";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            LoadLists(false);
            ViewBag.StudentName = _api.Get<AllocationReadDTO>("Allocations/" + id)?.StudentName;
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _api.Delete("Allocations/" + id);
            if (result.Success)
                TempData["Success"] = "Allocation deleted";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction("Index");
        }
    }
}
