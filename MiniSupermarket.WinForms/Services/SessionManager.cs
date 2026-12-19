namespace MiniSupermarket.WinForms.Services
{
    /// <summary>Lưu Token JWT và thông tin người dùng sau khi đăng nhập</summary>
    public static class SessionManager
    {
        public static string Token { get; set; } = string.Empty;
        public static string Username { get; set; } = string.Empty;
        public static string FullName { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty;

        public static bool IsLoggedIn => !string.IsNullOrEmpty(Token);
        public static bool IsAdmin => Role == "Admin";

        public static bool InRoles(params string[] roles) => roles.Contains(Role);

        public static void Clear()
        {
            Token = Username = FullName = Role = string.Empty;
        }
    }
}
