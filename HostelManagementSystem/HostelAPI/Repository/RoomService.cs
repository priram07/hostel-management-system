using HostelAPI.Data;
using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext dbContext;

        public RoomService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Room> GetAll()
        {
            return this.dbContext.Rooms.OrderBy(x => x.RoomNo).ToList();
        }

        // Rooms that still have a free bed
        public List<Room> GetAvailable()
        {
            var today = DateTime.Today;
            return this.dbContext.Rooms
                .Where(r => this.dbContext.Allocations
                    .Count(a => a.RoomId == r.Id && (a.ToDate == null || a.ToDate >= today)) < r.Capacity)
                .OrderBy(x => x.RoomNo)
                .ToList();
        }

        public Room? GetById(int id)
        {
            return this.dbContext.Rooms.FirstOrDefault(x => x.Id == id);
        }

        public ServiceResult AddRoom(Room room)
        {
            if (this.dbContext.Rooms.Any(x => x.RoomNo == room.RoomNo))
                return ServiceResult.Fail("Room number already exists");

            try
            {
                this.dbContext.Add(room);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Room was not saved"); }
        }

        public ServiceResult UpdateRoom(int id, Room room)
        {
            var data = GetById(id);
            if (data == null)
                return ServiceResult.Missing("Room not found");

            if (this.dbContext.Rooms.Any(x => x.RoomNo == room.RoomNo && x.Id != id))
                return ServiceResult.Fail("Room number already exists");

            var today = DateTime.Today;
            int occupants = this.dbContext.Allocations
                .Count(a => a.RoomId == id && (a.ToDate == null || a.ToDate >= today));
            if (room.Capacity < occupants)
                return ServiceResult.Fail($"Capacity cannot be less than the {occupants} current occupant(s)");

            try
            {
                data.RoomNo = room.RoomNo;
                data.Floor = room.Floor;
                data.Type = room.Type;
                data.Capacity = room.Capacity;
                data.MonthlyRent = room.MonthlyRent;

                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Room was not updated"); }
        }

        public ServiceResult DeleteRoom(int id)
        {
            var data = GetById(id);
            if (data == null)
                return ServiceResult.Missing("Room not found");

            if (this.dbContext.Allocations.Any(a => a.RoomId == id))
                return ServiceResult.Fail("Cannot delete: this room has allocation records");

            try
            {
                this.dbContext.Remove(data);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Room was not deleted"); }
        }
    }
}
