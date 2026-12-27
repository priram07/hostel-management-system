using AutoMapper;
using HostelWeb.DTOs;
using HostelWeb.Filters;
using HostelWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HostelWeb.Controllers
{
    // Staff handle complaints here. Students submit them from the portal.
    [CustomAuthorize("Admin", "Warden")]
    public class ComplaintController : Controller
    {
        private readonly ApiService _api;
        private readonly IMapper _mapper;

        public ComplaintController(ApiService api, IMapper mapper)
        {
            this._api = api;
            this._mapper = mapper;
        }

        public IActionResult Index()
        {
            var list = _api.Get<List<ComplaintReadDTO>>("Complaints") ?? new List<ComplaintReadDTO>();
            return View(list);
        }

        public IActionResult Edit(int id)
        {
            var data = _api.Get<ComplaintReadDTO>("Complaints/" + id);
            if (data == null)
                return NotFound();

            ViewBag.Statuses = new SelectList(new[] { "Open", "In progress", "Resolved" });
            ViewBag.StudentName = data.StudentName;
            return View(_mapper.Map<ComplaintUpdateDTO>(data));
        }

        [HttpPost]
        public IActionResult Edit(int id, ComplaintUpdateDTO model)
        {
            ViewBag.Statuses = new SelectList(new[] { "Open", "In progress", "Resolved" });

            if (ModelState.IsValid)
            {
                var result = _api.Put("Complaints/" + id, model);
                if (result.Success)
                {
                    TempData["Success"] = "Complaint updated";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", result.Error);
            }

            ViewBag.StudentName = _api.Get<ComplaintReadDTO>("Complaints/" + id)?.StudentName;
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _api.Delete("Complaints/" + id);
            if (result.Success)
                TempData["Success"] = "Complaint deleted";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction("Index");
        }
    }
}
