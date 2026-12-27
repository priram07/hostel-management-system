using HostelAPI.Data;
using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public class NoticeService : INoticeService
    {
        private readonly AppDbContext dbContext;

        public NoticeService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Notice> GetAll()
        {
            return this.dbContext.Notices.OrderByDescending(x => x.PostedDate).ToList();
        }

        public Notice? GetById(int id)
        {
            return this.dbContext.Notices.FirstOrDefault(x => x.Id == id);
        }

        public ServiceResult AddNotice(Notice notice)
        {
            try
            {
                notice.PostedDate = DateTime.Now;
                this.dbContext.Add(notice);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Notice was not saved"); }
        }

        public ServiceResult UpdateNotice(int id, Notice notice)
        {
            var data = GetById(id);
            if (data == null)
                return ServiceResult.Missing("Notice not found");

            try
            {
                data.Title = notice.Title;
                data.Message = notice.Message;

                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Notice was not updated"); }
        }

        public ServiceResult DeleteNotice(int id)
        {
            var data = GetById(id);
            if (data == null)
                return ServiceResult.Missing("Notice not found");

            try
            {
                this.dbContext.Remove(data);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Notice was not deleted"); }
        }
    }
}
