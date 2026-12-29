using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public interface INoticeService
    {
        List<Notice> GetAll();

        Notice? GetById(int id);

        ServiceResult AddNotice(Notice notice);

        ServiceResult UpdateNotice(int id, Notice notice);

        ServiceResult DeleteNotice(int id);
    }
}
