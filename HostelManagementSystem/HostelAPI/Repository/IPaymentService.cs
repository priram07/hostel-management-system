using HostelAPI.Helpers;
using HostelAPI.Models;

namespace HostelAPI.Repository
{
    public interface IPaymentService
    {
        List<Payment> GetAll();

        List<Payment> GetByStudent(int studentId);

        Payment? GetById(int id);

        ServiceResult AddPayment(Payment payment);

        ServiceResult UpdatePayment(int id, Payment payment);

        ServiceResult DeletePayment(int id);
    }
}
