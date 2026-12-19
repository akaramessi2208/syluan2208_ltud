using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Mọi vai trò đã đăng nhập đều được xem
    public class CategoriesController : ControllerBase
    {
        private readonly SupermarketDbContext _db;
        public CategoriesController(SupermarketDbContext db) => _db = db;

        // GET /api/categories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Categories.AsNoTracking().OrderBy(c => c.CategoryId).ToListAsync();
            return Ok(list);
        }

        // GET /api/categories/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cat = await _db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.CategoryId == id);
            if (cat == null) return NotFound(new { message = "Không tìm thấy nhóm hàng!" });
            return Ok(cat);
        }

        // GET /api/categories/search?keyword=
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });

            var list = await _db.Categories.AsNoTracking()
                .Where(c => c.CategoryName.Contains(keyword))
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
            return Ok(list);
        }

        // GET /api/categories/admin-dashboard - chỉ Admin
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            return Ok(new
            {
                message = "Chào mừng quản trị viên!",
                totalCategories = await _db.Categories.CountAsync(),
                totalProducts = await _db.Products.CountAsync(),
                totalCustomers = await _db.Customers.CountAsync(),
                totalOrders = await _db.Orders.CountAsync(),
                totalRevenue = await _db.Orders.SumAsync(o => o.FinalAmount)
            });
        }

        // GET /api/categories/staff-pos - Admin hoặc Cashier
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult StaffPos()
        {
            return Ok(new { message = "Khu vực bán hàng POS dành cho Admin và Thu ngân." });
        }

        // POST /api/categories - Admin hoặc Warehouse
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Category category)
        {
            if (await _db.Categories.AnyAsync(c => c.CategoryName == category.CategoryName))
                return Conflict(new { message = "Tên nhóm hàng đã tồn tại!" });

            category.CategoryId = 0;
            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
        }

        // PUT /api/categories/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Category category)
        {
            if (id != category.CategoryId)
                return BadRequest(new { message = "ID trên đường dẫn và trong dữ liệu không khớp!" });

            var existing = await _db.Categories.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy nhóm hàng!" });

            if (await _db.Categories.AnyAsync(c => c.CategoryName == category.CategoryName && c.CategoryId != id))
                return Conflict(new { message = "Tên nhóm hàng đã tồn tại!" });

            existing.CategoryName = category.CategoryName;
            existing.Description = category.Description;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/categories/{id} - 409 nếu nhóm còn sản phẩm
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Categories.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy nhóm hàng!" });

            if (await _db.Products.AnyAsync(p => p.CategoryId == id))
                return Conflict(new { message = "Không thể xóa: nhóm hàng vẫn còn sản phẩm!" });

            _db.Categories.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
