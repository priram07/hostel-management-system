using AutoMapper;
using HostelWeb.DTOs;
using HostelWeb.Filters;
using HostelWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HostelWeb.Controllers
{
    [CustomAuthorize("Admin")]
    public class UserController : Controller
    {
        private readonly ApiService _api;
        private readonly IMapper _mapper;

        public UserController(ApiService api, IMapper mapper)
        {
            this._api = api;
            this._mapper = mapper;
        }

        private void LoadLists()
        {
            var students = _api.Get<List<StudentReadDTO>>("Students") ?? new List<StudentReadDTO>();
            ViewBag.Students = new SelectList(students.Select(s => new { s.Id, Text = s.Name + " (ID " + s.Id + ")" }), "Id", "Text");
            ViewBag.Roles = new SelectList(new[] { "Admin", "Warden", "Student" });
        }

        public IActionResult Index()
        {
            var list = _api.Get<List<UserReadDTO>>("Users") ?? new List<UserReadDTO>();
            return View(list);
        }

        public IActionResult Create()
        {
            LoadLists();
            return View(new UserCreateDTO());
        }

        [HttpPost]
        public IActionResult Create(UserCreateDTO model)
        {
            if (ModelState.IsValid)
            {
                var result = _api.Post("Users", model);
                if (result.Success)
                {
                    TempData["Success"] = "User added";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", result.Error);
            }

            LoadLists();
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var data = _api.Get<UserReadDTO>("Users/" + id);
            if (data == null)
                return NotFound();

            LoadLists();
            ViewBag.Username = data.Username;
            return View(_mapper.Map<UserUpdateDTO>(data));
        }

        [HttpPost]
        public IActionResult Edit(int id, UserUpdateDTO model)
        {
            if (ModelState.IsValid)
            {
                var result = _api.Put("Users/" + id, model);
                if (result.Success)
                {
                    TempData["Success"] = "User updated";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", result.Error);
            }

            LoadLists();
            ViewBag.Username = _api.Get<UserReadDTO>("Users/" + id)?.Username;
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _api.Delete("Users/" + id);
            if (result.Success)
                TempData["Success"] = "User deleted";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction("Index");
        }
    }
}
