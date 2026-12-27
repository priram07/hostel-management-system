using HostelAPI.Data;
using HostelAPI.Helpers;
using HostelAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HostelAPI.Repository
{
    public class ComplaintService : IComplaintService
    {
        private readonly AppDbContext dbContext;

        public ComplaintService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        private IQueryable<Complaint> Query()
        {
            return this.dbContext.Complaints.Include(x => x.Student);
        }

        public List<Complaint> GetAll()
        {
            return Query().OrderByDescending(x => x.Id).ToList();
        }

        public List<Complaint> GetByStudent(int studentId)
        {
            return Query().Where(x => x.StudentId == studentId).OrderByDescending(x => x.Id).ToList();
        }

        public Complaint? GetById(int id)
        {
            return Query().FirstOrDefault(x => x.Id == id);
        }

        public ServiceResult AddComplaint(Complaint complaint)
        {
            if (!this.dbContext.Students.Any(x => x.Id == complaint.StudentId))
                return ServiceResult.Fail("Student not found");

            try
            {
                complaint.Status = "Open";
                this.dbContext.Add(complaint);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Complaint was not saved"); }
        }

        public ServiceResult UpdateComplaint(int id, Complaint complaint)
        {
            var data = this.dbContext.Complaints.FirstOrDefault(x => x.Id == id);
            if (data == null)
                return ServiceResult.Missing("Complaint not found");

            try
            {
                data.Title = complaint.Title;
                data.Description = complaint.Description;
                data.Status = complaint.Status;

                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Complaint was not updated"); }
        }

        public ServiceResult DeleteComplaint(int id)
        {
            var data = this.dbContext.Complaints.FirstOrDefault(x => x.Id == id);
            if (data == null)
                return ServiceResult.Missing("Complaint not found");

            try
            {
                this.dbContext.Remove(data);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Complaint was not deleted"); }
        }
    }
}
