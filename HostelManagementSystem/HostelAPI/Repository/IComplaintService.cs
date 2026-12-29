using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public interface IComplaintService
    {
        List<Complaint> GetAll();

        List<Complaint> GetByStudent(int studentId);

        Complaint? GetById(int id);

        ServiceResult AddComplaint(Complaint complaint);

        ServiceResult UpdateComplaint(int id, Complaint complaint);

        ServiceResult DeleteComplaint(int id);
    }
}
