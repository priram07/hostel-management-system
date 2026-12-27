using AutoMapper;
using HostelWeb.DTOs;
using HostelWeb.Filters;
using HostelWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HostelWeb.Controllers
{
    [CustomAuthorize("Admin", "Warden")]
    public class PaymentController : Controller
    {
        private readonly ApiService _api;
        private readonly IMapper _mapper;

        public PaymentController(ApiService api, IMapper mapper)
        {
            this._api = api;
            this._mapper = mapper;
        }

        private void LoadLists()
        {
            var students = _api.Get<List<StudentReadDTO>>("Students") ?? new List<StudentReadDTO>();
            ViewBag.Students = new SelectList(students.Select(s => new { s.Id, Text = s.Name + " (ID " + s.Id + ")" }), "Id", "Text");
            ViewBag.Statuses = new SelectList(new[] { "Pending", "Paid" });
        }

        public IActionResult Index()
        {
            var list = _api.Get<List<PaymentReadDTO>>("Payments") ?? new List<PaymentReadDTO>();
            return View(list);
        }

        public IActionResult Create()
        {
            LoadLists();
            return View(new PaymentCreateDTO { Month = DateTime.Today.ToString("yyyy-MM"), Status = "Pending" });
        }

        [HttpPost]
        public IActionResult Create(PaymentCreateDTO model)
        {
            if (!ModelState.IsValid)
            {
                LoadLists();
                return View(model);
            }

            var result = _api.Post("Payments", model);
            if (result.Success)
            {
                TempData["Success"] = "Payment added";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            LoadLists();
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var data = _api.Get<PaymentReadDTO>("Payments/" + id);
            if (data == null)
                return NotFound();

            LoadLists();
            ViewBag.StudentName = data.StudentName;
            return View(_mapper.Map<PaymentUpdateDTO>(data));
        }

        [HttpPost]
        public IActionResult Edit(int id, PaymentUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                LoadLists();
                ViewBag.StudentName = _api.Get<PaymentReadDTO>("Payments/" + id)?.StudentName;
                return View(model);
            }

            var result = _api.Put("Payments/" + id, model);
            if (result.Success)
            {
                TempData["Success"] = "Payment updated";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            LoadLists();
            ViewBag.StudentName = _api.Get<PaymentReadDTO>("Payments/" + id)?.StudentName;
            return View(model);
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var result = _api.Delete("Payments/" + id);
            if (result.Success)
                TempData["Success"] = "Payment deleted";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction("Index");
        }
    }
}
