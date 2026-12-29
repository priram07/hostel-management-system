using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public interface IAllocationService
    {
        List<Allocation> GetAll();

        List<Allocation> GetByStudent(int studentId);

        Allocation? GetById(int id);

        ServiceResult AddAllocation(Allocation allocation);

        ServiceResult UpdateAllocation(int id, Allocation allocation);

        ServiceResult DeleteAllocation(int id);
    }
}
