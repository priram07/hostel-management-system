using HostelWeb.DTOs;
using HostelWeb.Filters;
using HostelWeb.Models;
using HostelWeb.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HostelWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _api;

        public HomeController(ApiService api)
        {
            this._api = api;
        }

        // Dashboard: different for staff and students
        [CustomAuthorize]
        public IActionResult Index()
        {
            var notices = (_api.Get<List<NoticeReadDTO>>("Notices") ?? new List<NoticeReadDTO>()).Take(3).ToList();

            if (HttpContext.Session.GetString("UserRole") == "Student")
            {
                int studentId = HttpContext.Session.GetInt32("StudentId") ?? 0;
                var allocations = _api.Get<List<AllocationReadDTO>>("Allocations/student/" + studentId) ?? new List<AllocationReadDTO>();
                var payments = _api.Get<List<PaymentReadDTO>>("Payments/student/" + studentId) ?? new List<PaymentReadDTO>();
                var complaints = _api.Get<List<ComplaintReadDTO>>("Complaints/student/" + studentId) ?? new List<ComplaintReadDTO>();

                return View("StudentDashboard", new StudentDashboardViewModel
                {
                    Room = allocations.FirstOrDefault(a => a.IsActive),
                    PendingPayments = payments.Count(p => p.Status == "Pending"),
                    OpenComplaints = complaints.Count(c => c.Status != "Resolved"),
                    Notices = notices
                });
            }

            var rooms = _api.Get<List<RoomReadDTO>>("Rooms") ?? new List<RoomReadDTO>();
            var available = _api.Get<List<RoomReadDTO>>("Rooms/available") ?? new List<RoomReadDTO>();
            var students = _api.Get<List<StudentReadDTO>>("Students") ?? new List<StudentReadDTO>();
            var allAllocations = _api.Get<List<AllocationReadDTO>>("Allocations") ?? new List<AllocationReadDTO>();
            var allPayments = _api.Get<List<PaymentReadDTO>>("Payments") ?? new List<PaymentReadDTO>();
            var allComplaints = _api.Get<List<ComplaintReadDTO>>("Complaints") ?? new List<ComplaintReadDTO>();

            return View(new StaffDashboardViewModel
            {
                Rooms = rooms.Count,
                AvailableRooms = available.Count,
                Students = students.Count,
                ActiveAllocations = allAllocations.Count(a => a.IsActive),
                PendingPayments = allPayments.Count(p => p.Status == "Pending"),
                OpenComplaints = allComplaints.Count(c => c.Status != "Resolved"),
                Notices = notices
            });
        }

        // Theme cookie: light or dark
        public IActionResult Theme(string mode)
        {
            Response.Cookies.Append("Theme", mode == "dark" ? "dark" : "light",
                new CookieOptions { Expires = DateTimeOffset.Now.AddYears(1), HttpOnly = true, IsEssential = true });

            string? back = Request.Headers.Referer;
            if (!string.IsNullOrEmpty(back) && Uri.TryCreate(back, UriKind.Absolute, out var uri) && uri.Host == Request.Host.Host)
                return Redirect(back);

            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
