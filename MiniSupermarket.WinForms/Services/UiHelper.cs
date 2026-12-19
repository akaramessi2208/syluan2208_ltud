using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms.Services
{
    /// <summary>Hàm dựng nhanh điều khiển bằng code để các Form gọn, dễ đọc</summary>
    public static class UiHelper
    {
        public static readonly Color Blue = Color.FromArgb(0, 120, 215);
        public static readonly Color Green = Color.FromArgb(40, 167, 69);
        public static readonly Color Orange = Color.FromArgb(240, 140, 0);
        public static readonly Color Red = Color.FromArgb(220, 53, 69);
        public static readonly Color Gray = Color.FromArgb(108, 117, 125);

        public static Label Lbl(string text, int x, int y) =>
            new Label { Text = text, Left = x, Top = y + 4, AutoSize = true };

        public static TextBox Txt(int x, int y, int w = 200) =>
            new TextBox { Left = x, Top = y, Width = w };

        public static Button Btn(string text, int x, int y, Color back, int w = 90) =>
            new Button
            {
                Text = text, Left = x, Top = y, Width = w, Height = 32,
                BackColor = back, ForeColor = Color.White, FlatStyle = FlatStyle.Flat
            };

        public static NumericUpDown Num(int x, int y, int w, decimal max) =>
            new NumericUpDown { Left = x, Top = y, Width = w, Minimum = 0, Maximum = max, ThousandsSeparator = true };

        public static DataGridView Grid() =>
            new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

        public static void Header(DataGridView g, string column, string text)
        {
            var col = g.Columns[column];
            if (col != null) col.HeaderText = text;
        }

        public static void Info(string msg) =>
            MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Error(string msg) =>
            MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirm(string msg) =>
            MessageBox.Show(msg, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public const string ConnectError =
            "Không kết nối được tới API. Hãy chạy project MiniSupermarket.API trước (kiểm tra BaseUrl trong ApiClientService.cs).";
    }
}
