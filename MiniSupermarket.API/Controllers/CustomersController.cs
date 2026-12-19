using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Toàn bộ lớp: Admin và Thu ngân
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _db;
        public CustomersController(SupermarketDbContext db) => _db = db;

        // GET /api/customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Customers.AsNoTracking().OrderBy(c => c.CustomerId).ToListAsync();
            return Ok(list);
        }

        // GET /api/customers/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var c = await _db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.CustomerId == id);
            if (c == null) return NotFound(new { message = "Không tìm thấy khách hàng!" });
            return Ok(c);
        }

        // GET /api/customers/search?keyword= (theo tên hoặc số điện thoại)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });

            var list = await _db.Customers.AsNoTracking()
                .Where(c => c.CustomerName.Contains(keyword) || c.PhoneNumber.Contains(keyword))
                .OrderBy(c => c.CustomerId)
                .ToListAsync();
            return Ok(list);
        }

        // POST /api/customers - trùng SĐT trả 409
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer customer)
        {
            if (await _db.Customers.AnyAsync(c => c.PhoneNumber == customer.PhoneNumber))
                return Conflict(new { message = "Số điện thoại đã được đăng ký!" });

            customer.CustomerId = 0;
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }

        // PUT /api/customers/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer customer)
        {
            if (id != customer.CustomerId)
                return BadRequest(new { message = "ID trên đường dẫn và trong dữ liệu không khớp!" });

            var existing = await _db.Customers.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy khách hàng!" });

            if (await _db.Customers.AnyAsync(c => c.PhoneNumber == customer.PhoneNumber && c.CustomerId != id))
                return Conflict(new { message = "Số điện thoại đã được đăng ký!" });

            existing.CustomerName = customer.CustomerName;
            existing.PhoneNumber = customer.PhoneNumber;
            existing.Address = customer.Address;
            existing.RewardPoints = customer.RewardPoints;
            existing.MembershipRank = customer.MembershipRank;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/customers/{id} - chỉ Admin; 409 nếu khách đã có hóa đơn
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Customers.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy khách hàng!" });

            if (await _db.Orders.AnyAsync(o => o.CustomerId == id))
                return Conflict(new { message = "Không thể xóa: khách hàng đã có hóa đơn mua hàng!" });

            _db.Customers.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
