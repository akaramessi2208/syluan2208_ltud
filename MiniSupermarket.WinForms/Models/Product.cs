using System.Text.Json.Serialization;

namespace MiniSupermarket.WinForms.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string? ConnectionProtocol { get; set; }
        public int WarrantyMonths { get; set; }
        public int CategoryId { get; set; }

        // Nhóm hàng trả về kèm theo (Eager Loading); không gửi lại khi POST/PUT
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Category? Category { get; set; }

        // Cột hiển thị tên nhóm trên lưới
        [JsonIgnore]
        public string CategoryName => Category?.CategoryName ?? string.Empty;
    }
}
