using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Xem: mọi vai trò (thu ngân cần tra giá khi bán hàng)
    public class ProductsController : ControllerBase
    {
        private readonly SupermarketDbContext _db;
        public ProductsController(SupermarketDbContext db) => _db = db;

        // GET /api/products - Eager Loading nhóm hàng bằng Include
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _db.Products.AsNoTracking()
                .Include(p => p.Category)
                .OrderBy(p => p.ProductId)
                .ToListAsync();
            return Ok(list);
        }

        // GET /api/products/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _db.Products.AsNoTracking().Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.ProductId == id);
            if (p == null) return NotFound(new { message = "Không tìm thấy sản phẩm!" });
            return Ok(p);
        }

        // GET /api/products/barcode/{barcode} - tra cứu khi quét mã tại POS
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            var p = await _db.Products.AsNoTracking().Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Barcode == barcode);
            if (p == null) return NotFound(new { message = "Không tìm thấy mã vạch này!" });
            return Ok(p);
        }

        // GET /api/products/search?keyword= (theo tên hoặc mã vạch)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });

            var list = await _db.Products.AsNoTracking().Include(p => p.Category)
                .Where(p => p.ProductName.Contains(keyword) || p.Barcode.Contains(keyword))
                .OrderBy(p => p.ProductId)
                .ToListAsync();
            return Ok(list);
        }

        // POST /api/products - Admin hoặc Warehouse
        [HttpPost]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Create([FromBody] Product product)
        {
            if (!await _db.Categories.AnyAsync(c => c.CategoryId == product.CategoryId))
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            if (await _db.Products.AnyAsync(p => p.Barcode == product.Barcode))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });

            product.ProductId = 0;
            product.Category = null;
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
        }

        // PUT /api/products/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Update(int id, [FromBody] Product product)
        {
            if (id != product.ProductId)
                return BadRequest(new { message = "ID trên đường dẫn và trong dữ liệu không khớp!" });

            var existing = await _db.Products.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy sản phẩm!" });

            if (!await _db.Categories.AnyAsync(c => c.CategoryId == product.CategoryId))
                return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
            if (await _db.Products.AnyAsync(p => p.Barcode == product.Barcode && p.ProductId != id))
                return Conflict(new { message = "Mã vạch đã tồn tại!" });

            existing.Barcode = product.Barcode;
            existing.ProductName = product.ProductName;
            existing.Price = product.Price;
            existing.StockQuantity = product.StockQuantity;
            existing.ConnectionProtocol = product.ConnectionProtocol;
            existing.WarrantyMonths = product.WarrantyMonths;
            existing.CategoryId = product.CategoryId;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE /api/products/{id} - 409 nếu sản phẩm đã có trong hóa đơn
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Warehouse")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _db.Products.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Không tìm thấy sản phẩm!" });

            if (await _db.OrderDetails.AnyAsync(d => d.ProductId == id))
                return Conflict(new { message = "Không thể xóa: sản phẩm đã phát sinh trong hóa đơn!" });

            _db.Products.Remove(existing);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
