using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    /// <summary>
    /// Thiết bị Smart Home: giá bán lẻ, tồn kho và thông tin kỹ thuật đặc thù
    /// Ánh xạ bảng [Products]
    /// </summary>
    [Table("Products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        // Mã vạch quét tại quầy POS (duy nhất)
        [Required(ErrorMessage = "Mã vạch không được để trống!")]
        [StringLength(50, ErrorMessage = "Mã vạch không vượt quá 50 ký tự!")]
        public string Barcode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [StringLength(150, ErrorMessage = "Tên sản phẩm không vượt quá 150 ký tự!")]
        public string ProductName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0!")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm!")]
        public int StockQuantity { get; set; }

        // --- Thuộc tính đặc thù Smart Home ---

        // Giao thức kết nối: Wi-Fi, Zigbee, Bluetooth, Z-Wave, Matter...
        [StringLength(50)]
        public string? ConnectionProtocol { get; set; }

        // Thời hạn bảo hành (tháng)
        [Range(0, 120)]
        public int WarrantyMonths { get; set; } = 12;

        // Khóa ngoại -> Categories
        [Required]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }

        [JsonIgnore]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
