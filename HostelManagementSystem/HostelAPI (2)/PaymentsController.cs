using AutoMapper;
using HostelAPI.DTOs;
using HostelAPI.Models;
using HostelAPI.Repository;
using Microsoft.AspNetCore.Mvc;

namespace HostelAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ApiBaseController
    {
        private readonly IPaymentService paymentService;
        private readonly IMapper mapper;

        public PaymentsController(IPaymentService paymentService, IMapper mapper)
        {
            this.paymentService = paymentService;
            this.mapper = mapper;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(this.mapper.Map<List<PaymentReadDTO>>(this.paymentService.GetAll()));
        }

        // For the student portal: "My Payments"
        [HttpGet("student/{studentId:int}")]
        public IActionResult GetByStudent(int studentId)
        {
            return Ok(this.mapper.Map<List<PaymentReadDTO>>(this.paymentService.GetByStudent(studentId)));
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var payment = this.paymentService.GetById(id);
            if (payment == null)
                return NotFound("Payment not found");

            return Ok(this.mapper.Map<PaymentReadDTO>(payment));
        }

        [HttpPost]
        public IActionResult Create(PaymentCreateDTO dto)
        {
            var payment = this.mapper.Map<Payment>(dto);
            var result = this.paymentService.AddPayment(payment);
            if (!result.Success)
                return Fail(result);

            var saved = this.paymentService.GetById(payment.Id);
            return CreatedAtAction(nameof(GetById), new { id = payment.Id }, this.mapper.Map<PaymentReadDTO>(saved));
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, PaymentUpdateDTO dto)
        {
            if (id != dto.Id)
                return BadRequest("Id in the URL and body do not match");

            var result = this.paymentService.UpdatePayment(id, this.mapper.Map<Payment>(dto));
            return result.Success ? NoContent() : Fail(result);
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var result = this.paymentService.DeletePayment(id);
            return result.Success ? NoContent() : Fail(result);
        }
    }
}
