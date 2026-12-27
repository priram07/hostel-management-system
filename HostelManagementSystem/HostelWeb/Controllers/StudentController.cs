using AutoMapper;
using HostelWeb.DTOs;
using HostelWeb.Filters;
using HostelWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace HostelWeb.Controllers
{
    [CustomAuthorize("Admin", "Warden")]
    public class StudentController : Controller
    {
        private readonly ApiService _api;
        private readonly IMapper _mapper;

        public StudentController(ApiService api, IMapper mapper)
        {
            this._api = api;
            this._mapper = mapper;
        }

        public IActionResult Index()
        {
            var list = _api.Get<List<StudentReadDTO>>("Students") ?? new List<StudentReadDTO>();
            return View(list);
        }

        public IActionResult Details(int id)
        {
            var data = _api.Get<StudentReadDTO>("Students/" + id);
            if (data == null)
                return NotFound();

            return View(data);
        }

        public IActionResult Create()
        {
            return View(new StudentCreateDTO { JoiningDate = DateTime.Today });
        }

        [HttpPost]
        public IActionResult Create(StudentCreateDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _api.Post("Students", model);
            if (result.Success)
            {
                TempData["Success"] = "Student added";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var data = _api.Get<StudentReadDTO>("Students/" + id);
            if (data == null)
                return NotFound();

            return View(_mapper.Map<StudentUpdateDTO>(data));
        }

        [HttpPost]
        public IActionResult Edit(int id, StudentUpdateDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _api.Put("Students/" + id, model);
            if (result.Success)
            {
                TempData["Success"] = "Student updated";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _api.Delete("Students/" + id);
            if (result.Success)
                TempData["Success"] = "Student deleted";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction("Index");
        }
    }
}
