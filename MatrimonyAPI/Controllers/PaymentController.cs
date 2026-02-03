using MatrimonyAPI.Data;
using MatrimonyAPI.Models.DTOs;
using MatrimonyAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MatrimonyAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PaymentController(AppDbContext context)
        {
            _context = context;
        }

        // CREATE PAYMENT
        [HttpPost]
        public async Task<IActionResult> CreatePayment([FromBody] PaymentDto dto)
        {
            if (dto == null)
                return BadRequest("Payment data is missing");

            var payment = new Payment
            {
                UserId = dto.UserId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                TransactionId = dto.TransactionId,
                PaymentStatus = "Success",
                CreatedAt = DateTime.UtcNow
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Payment saved successfully" });
        }

        // GET ALL PAYMENTS
        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments = await _context.Payments.ToListAsync();
            return Ok(payments);
        }

        // GET PAYMENTS BY USER
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetPaymentsByUser(int userId)
        {
            var payments = await _context.Payments
                .Where(p => p.UserId == userId)
                .ToListAsync();

            return Ok(payments);
        }
    }
}
