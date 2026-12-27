using HostelAPI.Data;
using HostelAPI.Helpers;
using HostelAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HostelAPI.Repository
{
    public class AllocationService : IAllocationService
    {
        private readonly AppDbContext dbContext;

        public AllocationService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        private IQueryable<Allocation> Query()
        {
            return this.dbContext.Allocations.Include(x => x.Student).Include(x => x.Room);
        }

        public List<Allocation> GetAll()
        {
            return Query().OrderByDescending(x => x.FromDate).ToList();
        }

        public List<Allocation> GetByStudent(int studentId)
        {
            return Query().Where(x => x.StudentId == studentId).OrderByDescending(x => x.FromDate).ToList();
        }

        public Allocation? GetById(int id)
        {
            return Query().FirstOrDefault(x => x.Id == id);
        }

        // Number of students currently living in a room (optionally ignoring one allocation)
        private int Occupants(int roomId, int? ignoreAllocationId = null)
        {
            var today = DateTime.Today;
            return this.dbContext.Allocations.Count(a => a.RoomId == roomId
                && a.Id != ignoreAllocationId
                && (a.ToDate == null || a.ToDate >= today));
        }

        public ServiceResult AddAllocation(Allocation allocation)
        {
            if (!this.dbContext.Students.Any(x => x.Id == allocation.StudentId))
                return ServiceResult.Fail("Student not found");

            var room = this.dbContext.Rooms.FirstOrDefault(x => x.Id == allocation.RoomId);
            if (room == null)
                return ServiceResult.Fail("Room not found");

            var today = DateTime.Today;
            if (this.dbContext.Allocations.Any(a => a.StudentId == allocation.StudentId && (a.ToDate == null || a.ToDate >= today)))
                return ServiceResult.Fail("This student already has an active room allocation");

            if (Occupants(room.Id) >= room.Capacity)
                return ServiceResult.Fail("This room is full");

            try
            {
                this.dbContext.Add(allocation);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Allocation was not saved"); }
        }

        public ServiceResult UpdateAllocation(int id, Allocation allocation)
        {
            var data = this.dbContext.Allocations.FirstOrDefault(x => x.Id == id);
            if (data == null)
                return ServiceResult.Missing("Allocation not found");

            var room = this.dbContext.Rooms.FirstOrDefault(x => x.Id == allocation.RoomId);
            if (room == null)
                return ServiceResult.Fail("Room not found");

            var today = DateTime.Today;
            bool willBeActive = allocation.ToDate == null || allocation.ToDate >= today;
            if (willBeActive && this.dbContext.Allocations.Any(a => a.StudentId == data.StudentId && a.Id != id && (a.ToDate == null || a.ToDate >= today)))
                return ServiceResult.Fail("This student already has an active room allocation");

            if (Occupants(room.Id, id) >= room.Capacity)
                return ServiceResult.Fail("This room is full");

            try
            {
                data.RoomId = allocation.RoomId;
                data.FromDate = allocation.FromDate;
                data.ToDate = allocation.ToDate;

                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Allocation was not updated"); }
        }

        public ServiceResult DeleteAllocation(int id)
        {
            var data = this.dbContext.Allocations.FirstOrDefault(x => x.Id == id);
            if (data == null)
                return ServiceResult.Missing("Allocation not found");

            try
            {
                this.dbContext.Remove(data);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Allocation was not deleted"); }
        }
    }
}
