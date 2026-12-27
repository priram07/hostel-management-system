using AutoMapper;
using HostelWeb.DTOs;
using HostelWeb.Filters;
using HostelWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace HostelWeb.Controllers
{
    [CustomAuthorize("Admin", "Warden")]
    public class RoomController : Controller
    {
        private readonly ApiService _api;
        private readonly IMapper _mapper;

        public RoomController(ApiService api, IMapper mapper)
        {
            this._api = api;
            this._mapper = mapper;
        }

        public IActionResult Index()
        {
            var list = _api.Get<List<RoomReadDTO>>("Rooms") ?? new List<RoomReadDTO>();
            return View(list);
        }

        public IActionResult Create()
        {
            return View(new RoomCreateDTO());
        }

        [HttpPost]
        public IActionResult Create(RoomCreateDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _api.Post("Rooms", model);
            if (result.Success)
            {
                TempData["Success"] = "Room added";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var data = _api.Get<RoomReadDTO>("Rooms/" + id);
            if (data == null)
                return NotFound();

            return View(_mapper.Map<RoomUpdateDTO>(data));
        }

        [HttpPost]
        public IActionResult Edit(int id, RoomUpdateDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _api.Put("Rooms/" + id, model);
            if (result.Success)
            {
                TempData["Success"] = "Room updated";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _api.Delete("Rooms/" + id);
            if (result.Success)
                TempData["Success"] = "Room deleted";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction("Index");
        }
    }
}
