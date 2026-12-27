using AutoMapper;
using HostelWeb.DTOs;
using HostelWeb.Filters;
using HostelWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace HostelWeb.Controllers
{
    [CustomAuthorize]
    public class NoticeController : Controller
    {
        private readonly ApiService _api;
        private readonly IMapper _mapper;

        public NoticeController(ApiService api, IMapper mapper)
        {
            this._api = api;
            this._mapper = mapper;
        }

        public IActionResult Index()
        {
            var list = _api.Get<List<NoticeReadDTO>>("Notices") ?? new List<NoticeReadDTO>();
            return View(list);
        }

        [CustomAuthorize("Admin", "Warden")]
        public IActionResult Create()
        {
            return View(new NoticeCreateDTO());
        }

        [HttpPost]
        [CustomAuthorize("Admin", "Warden")]
        public IActionResult Create(NoticeCreateDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _api.Post("Notices", model);
            if (result.Success)
            {
                TempData["Success"] = "Notice added";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            return View(model);
        }

        [CustomAuthorize("Admin", "Warden")]
        public IActionResult Edit(int id)
        {
            var data = _api.Get<NoticeReadDTO>("Notices/" + id);
            if (data == null)
                return NotFound();

            return View(_mapper.Map<NoticeUpdateDTO>(data));
        }

        [HttpPost]
        [CustomAuthorize("Admin", "Warden")]
        public IActionResult Edit(int id, NoticeUpdateDTO model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _api.Put("Notices/" + id, model);
            if (result.Success)
            {
                TempData["Success"] = "Notice updated";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", result.Error);
            return View(model);
        }

        [HttpPost]
        [CustomAuthorize("Admin", "Warden")]
        public IActionResult Delete(int id)
        {
            var result = _api.Delete("Notices/" + id);
            if (result.Success)
                TempData["Success"] = "Notice deleted";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction("Index");
        }
    }
}
