using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public interface IRoomService
    {
        List<Room> GetAll();

        List<Room> GetAvailable();

        Room? GetById(int id);

        ServiceResult AddRoom(Room room);

        ServiceResult UpdateRoom(int id, Room room);

        ServiceResult DeleteRoom(int id);
    }
}
