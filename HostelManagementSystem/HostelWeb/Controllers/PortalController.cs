using HostelWeb.DTOs;
using HostelWeb.Filters;
using HostelWeb.Models;
using HostelWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace HostelWeb.Controllers
{
    // Student portal
    [CustomAuthorize("Student")]
    public class PortalController : Controller
    {
        private readonly ApiService _api;

        public PortalController(ApiService api)
        {
            this._api = api;
        }

        private int StudentId => HttpContext.Session.GetInt32("StudentId") ?? 0;

        public IActionResult MyProfile()
        {
            var student = _api.Get<StudentReadDTO>("Students/" + StudentId);

            return View(student);
        }

        public IActionResult MyRoom()
        {
            var allocations = _api.Get<List<AllocationReadDTO>>("Allocations/student/" + StudentId) ?? new List<AllocationReadDTO>();

            var current = allocations.FirstOrDefault(a => a.IsActive);
            if (current != null)
                ViewBag.Room = _api.Get<RoomReadDTO>("Rooms/" + current.RoomId);

            return View(allocations);
        }

        public IActionResult MyPayments()
        {
            var payments = _api.Get<List<PaymentReadDTO>>("Payments/student/" + StudentId) ?? new List<PaymentReadDTO>();
            return View(payments);
        }

        public IActionResult MyComplaints()
        {
            return View(new MyComplaintsViewModel
            {
                Complaints = _api.Get<List<ComplaintReadDTO>>("Complaints/student/" + StudentId) ?? new List<ComplaintReadDTO>()
            });
        }

        [HttpPost]
        public IActionResult MyComplaints(MyComplaintsViewModel model)
        {
            
            model.NewComplaint.StudentId = StudentId;
            ModelState.Remove("NewComplaint.StudentId");

            if (ModelState.IsValid)
            {
                var result = _api.Post("Complaints", model.NewComplaint);
                if (result.Success)
                {
                    TempData["Success"] = "Complaint submitted";
                    return RedirectToAction("MyComplaints");
                }

                ModelState.AddModelError("", result.Error);
            }

            model.Complaints = _api.Get<List<ComplaintReadDTO>>("Complaints/student/" + StudentId) ?? new List<ComplaintReadDTO>();
            return View(model);
        }
    }
}
