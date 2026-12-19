using MiniSupermarket.WinForms.Services;

namespace MiniSupermarket.WinForms
{
    /// <summary>
    /// Khung điều hướng đơn (Single-Form Shell): Sidebar bên trái + vùng nội dung bên phải,
    /// ẩn/hiện chức năng theo vai trò Admin / Cashier / Warehouse.
    /// </summary>
    public class FormMain : Form
    {
        private readonly Panel panelSidebar = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Color.FromArgb(24, 30, 48) };
        private readonly Panel panelTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.White };
        private readonly Panel panelContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(244, 245, 247) };
        private readonly Label lblTitle = new Label { Text = "BÀN LÀM VIỆC HỆ THỐNG", Font = new Font("Segoe UI", 14, FontStyle.Bold), AutoSize = true, Left = 20, Top = 16 };
        private readonly Label lblUserInfo = new Label { Font = new Font("Segoe UI", 10), AutoSize = true, Top = 20 };
        private Form? _current;
        private int _navTop = 70;
        private Action? _firstAllowed;

        public FormMain()
        {
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho - Siêu thị Mini Smart Home";
            ClientSize = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;

            lblUserInfo.Text = $"Xin chào: {SessionManager.FullName} ({SessionManager.Role})";
            panelTop.Controls.Add(lblTitle);
            panelTop.Controls.Add(lblUserInfo);
            panelTop.Resize += (_, _) => lblUserInfo.Left = panelTop.Width - lblUserInfo.Width - 20;

            var logo = new Label
            {
                Text = "🏠 SmartHome Mart", ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = false, Width = 230, Height = 50, Left = 0, Top = 10,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelSidebar.Controls.Add(logo);

            // Phân quyền theo bài giảng Buổi 4
            AddNav("🛒 Bán hàng (POS)", () => ComingSoon("Bán hàng (POS)"), "Admin", "Cashier");
            AddNav("📁 Quản lý Danh mục", () => OpenChild(new FormCategoryManagement(), "QUẢN LÝ NHÓM HÀNG"), "Admin", "Warehouse");
            AddNav("📦 Quản lý Sản phẩm", () => OpenChild(new FormProductManagement(), "QUẢN LÝ SẢN PHẨM SMART HOME"), "Admin", "Warehouse");
            AddNav("👥 Quản lý Khách hàng", () => OpenChild(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG THÀNH VIÊN"), "Admin", "Cashier");
            AddNav("📊 Báo cáo Doanh thu", () => ComingSoon("Báo cáo doanh thu"), "Admin");
            AddNav("🛡 Quản trị Tài khoản", () => ComingSoon("Quản trị tài khoản"), "Admin");

            var btnLogout = new Button
            {
                Text = "⏻ Đăng xuất", Dock = DockStyle.Bottom, Height = 48,
                FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(180, 40, 50)
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (_, _) => { SessionManager.Clear(); Close(); };
            panelSidebar.Controls.Add(btnLogout);

            // Thứ tự Add: vùng Fill trước, rồi Top, rồi Left
            Controls.Add(panelContent);
            Controls.Add(panelTop);
            Controls.Add(panelSidebar);

            Shown += (_, _) => _firstAllowed?.Invoke();
        }

        private void AddNav(string text, Action onClick, params string[] roles)
        {
            if (!SessionManager.InRoles(roles)) return;   // không đủ quyền thì ẩn hẳn nút

            var btn = new Button
            {
                Text = "  " + text, Left = 0, Top = _navTop, Width = 230, Height = 45,
                FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (_, _) => onClick();
            panelSidebar.Controls.Add(btn);
            _navTop += 48;

            if (_firstAllowed == null && !text.Contains("POS") && !text.Contains("Báo cáo") && !text.Contains("Tài khoản"))
                _firstAllowed = onClick;   // tự mở chức năng đầu tiên đã được xây dựng
        }

        private void OpenChild(Form child, string title)
        {
            if (_current != null) { _current.Close(); _current.Dispose(); }
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            panelContent.Controls.Add(child);
            lblTitle.Text = title;
            child.Show();
            _current = child;
        }

        private static void ComingSoon(string name) =>
            UiHelper.Info($"Chức năng \"{name}\" sẽ được triển khai ở các buổi tiếp theo.");
    }
}
