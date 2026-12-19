using System.Net.Http.Json;
using MiniSupermarket.WinForms.Models;
using MiniSupermarket.WinForms.Services;

namespace MiniSupermarket.WinForms
{
    public class FormCategoryManagement : Form
    {
        private readonly TextBox txtId = UiHelper.Txt(110, 15, 80);
        private readonly TextBox txtName = UiHelper.Txt(110, 50, 320);
        private readonly TextBox txtDesc = UiHelper.Txt(110, 85, 320);
        private readonly TextBox txtSearch = UiHelper.Txt(590, 15, 200);
        private readonly Button btnAdd = UiHelper.Btn("Thêm", 110, 125, UiHelper.Green);
        private readonly Button btnUpdate = UiHelper.Btn("Sửa", 210, 125, UiHelper.Orange);
        private readonly Button btnDelete = UiHelper.Btn("Xóa", 310, 125, UiHelper.Red);
        private readonly Button btnClear = UiHelper.Btn("Nhập mới", 410, 125, UiHelper.Gray);
        private readonly Button btnSearch = UiHelper.Btn("Tìm kiếm", 800, 12, UiHelper.Blue);
        private readonly Button btnReload = UiHelper.Btn("Tải lại", 900, 12, UiHelper.Gray);
        private readonly DataGridView dgv = UiHelper.Grid();

        public FormCategoryManagement()
        {
            Text = "Quản lý Nhóm hàng";
            Size = new Size(1000, 600);

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 175, BackColor = Color.White };
            txtId.ReadOnly = true;
            pnlTop.Controls.AddRange(new Control[]
            {
                UiHelper.Lbl("Mã nhóm:", 15, 15), txtId,
                UiHelper.Lbl("Tên nhóm:", 15, 50), txtName,
                UiHelper.Lbl("Mô tả:", 15, 85), txtDesc,
                btnAdd, btnUpdate, btnDelete, btnClear,
                UiHelper.Lbl("Từ khóa:", 520, 15), txtSearch, btnSearch, btnReload
            });
            Controls.Add(dgv);      // Fill add trước
            Controls.Add(pnlTop);

            // Chỉ Admin / Warehouse được thêm - sửa - xóa
            bool canEdit = SessionManager.InRoles("Admin", "Warehouse");
            btnAdd.Enabled = btnUpdate.Enabled = btnDelete.Enabled = canEdit;

            Load += async (_, _) => await LoadDataAsync();
            dgv.SelectionChanged += (_, _) => FillFromSelected();
            btnReload.Click += async (_, _) => { txtSearch.Clear(); await LoadDataAsync(); };
            btnSearch.Click += async (_, _) => await LoadDataAsync(txtSearch.Text);
            btnClear.Click += (_, _) => ClearInputs();
            btnAdd.Click += async (_, _) => await AddAsync();
            btnUpdate.Click += async (_, _) => await UpdateAsync();
            btnDelete.Click += async (_, _) => await DeleteAsync();
        }

        private async Task LoadDataAsync(string? keyword = null)
        {
            try
            {
                var url = string.IsNullOrWhiteSpace(keyword)
                    ? "api/categories"
                    : $"api/categories/search?keyword={Uri.EscapeDataString(keyword.Trim())}";
                var resp = await ApiClientService.GetAuthenticatedClient().GetAsync(url);
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }

                var list = await resp.Content.ReadFromJsonAsync<List<Category>>() ?? new List<Category>();
                dgv.DataSource = list;
                UiHelper.Header(dgv, "CategoryId", "Mã nhóm");
                UiHelper.Header(dgv, "CategoryName", "Tên nhóm hàng");
                UiHelper.Header(dgv, "Description", "Mô tả");
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private void FillFromSelected()
        {
            if (dgv.CurrentRow?.DataBoundItem is Category c)
            {
                txtId.Text = c.CategoryId.ToString();
                txtName.Text = c.CategoryName;
                txtDesc.Text = c.Description ?? string.Empty;
            }
        }

        private void ClearInputs()
        {
            txtId.Clear(); txtName.Clear(); txtDesc.Clear();
            dgv.ClearSelection();
            txtName.Focus();
        }

        private async Task AddAsync()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { UiHelper.Error("Tên nhóm hàng không được để trống!"); return; }
            try
            {
                var body = new Category { CategoryName = txtName.Text.Trim(), Description = txtDesc.Text.Trim() };
                var resp = await ApiClientService.GetAuthenticatedClient().PostAsJsonAsync("api/categories", body);
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                UiHelper.Info("Thêm nhóm hàng thành công!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private async Task UpdateAsync()
        {
            if (!int.TryParse(txtId.Text, out int id)) { UiHelper.Error("Hãy chọn một nhóm hàng trên lưới!"); return; }
            if (string.IsNullOrWhiteSpace(txtName.Text)) { UiHelper.Error("Tên nhóm hàng không được để trống!"); return; }
            try
            {
                var body = new Category { CategoryId = id, CategoryName = txtName.Text.Trim(), Description = txtDesc.Text.Trim() };
                var resp = await ApiClientService.GetAuthenticatedClient().PutAsJsonAsync($"api/categories/{id}", body);
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                UiHelper.Info("Cập nhật thành công!");
                await LoadDataAsync();
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private async Task DeleteAsync()
        {
            if (!int.TryParse(txtId.Text, out int id)) { UiHelper.Error("Hãy chọn một nhóm hàng trên lưới!"); return; }
            if (!UiHelper.Confirm($"Xóa nhóm hàng \"{txtName.Text}\"?")) return;
            try
            {
                var resp = await ApiClientService.GetAuthenticatedClient().DeleteAsync($"api/categories/{id}");
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                UiHelper.Info("Đã xóa nhóm hàng!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }
    }
}
