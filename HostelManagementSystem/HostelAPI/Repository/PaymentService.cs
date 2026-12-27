using HostelAPI.Data;
using HostelAPI.Helpers;
using HostelAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace HostelAPI.Repository
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext dbContext;

        public PaymentService(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        private IQueryable<Payment> Query()
        {
            return this.dbContext.Payments.Include(x => x.Student);
        }

        public List<Payment> GetAll()
        {
            return Query().OrderByDescending(x => x.Month).ToList();
        }

        public List<Payment> GetByStudent(int studentId)
        {
            return Query().Where(x => x.StudentId == studentId).OrderByDescending(x => x.Month).ToList();
        }

        public Payment? GetById(int id)
        {
            return Query().FirstOrDefault(x => x.Id == id);
        }

        // Paid needs a paid date, Pending must not have one
        private static void FixPaidDate(Payment payment)
        {
            if (payment.Status == "Paid")
                payment.PaidDate ??= DateTime.Now;
            else
                payment.PaidDate = null;
        }

        public ServiceResult AddPayment(Payment payment)
        {
            if (!this.dbContext.Students.Any(x => x.Id == payment.StudentId))
                return ServiceResult.Fail("Student not found");

            if (this.dbContext.Payments.Any(x => x.StudentId == payment.StudentId && x.Month == payment.Month))
                return ServiceResult.Fail("A payment for this student and month already exists");

            try
            {
                FixPaidDate(payment);
                this.dbContext.Add(payment);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Payment was not saved"); }
        }

        public ServiceResult UpdatePayment(int id, Payment payment)
        {
            var data = this.dbContext.Payments.FirstOrDefault(x => x.Id == id);
            if (data == null)
                return ServiceResult.Missing("Payment not found");

            if (this.dbContext.Payments.Any(x => x.StudentId == data.StudentId && x.Month == payment.Month && x.Id != id))
                return ServiceResult.Fail("A payment for this student and month already exists");

            try
            {
                FixPaidDate(payment);
                data.Month = payment.Month;
                data.Amount = payment.Amount;
                data.Status = payment.Status;
                data.PaidDate = payment.PaidDate;

                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Payment was not updated"); }
        }

        public ServiceResult DeletePayment(int id)
        {
            var data = this.dbContext.Payments.FirstOrDefault(x => x.Id == id);
            if (data == null)
                return ServiceResult.Missing("Payment not found");

            try
            {
                this.dbContext.Remove(data);
                this.dbContext.SaveChanges();
                return ServiceResult.Ok();
            }
            catch (Exception) { return ServiceResult.Fail("Payment was not deleted"); }
        }
    }
}
