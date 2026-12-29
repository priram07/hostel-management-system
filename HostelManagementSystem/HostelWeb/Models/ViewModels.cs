using HostelWeb.DTOs;

namespace HostelWeb.Models
{
    public class StaffDashboardViewModel
    {
        public int Rooms { get; set; }

        public int AvailableRooms { get; set; }

        public int Students { get; set; }

        public int ActiveAllocations { get; set; }

        public int PendingPayments { get; set; }

        public int OpenComplaints { get; set; }

        public List<NoticeReadDTO> Notices { get; set; } = new();
    }

    public class StudentDashboardViewModel
    {
        public AllocationReadDTO? Room { get; set; }

        public int PendingPayments { get; set; }

        public int OpenComplaints { get; set; }

        public List<NoticeReadDTO> Notices { get; set; } = new();
    }

    public class MyComplaintsViewModel
    {
        public List<ComplaintReadDTO> Complaints { get; set; } = new();

        public ComplaintCreateDTO NewComplaint { get; set; } = new();
    }
}
