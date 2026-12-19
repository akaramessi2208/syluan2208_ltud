using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models
{
    /// <summary>Dữ liệu đăng nhập gửi lên từ WinForms / Swagger</summary>
    public class LoginRequest
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập!")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu!")]
        public string Password { get; set; } = string.Empty;
    }
}
