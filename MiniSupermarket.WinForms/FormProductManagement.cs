using System.Net.Http.Json;
using MiniSupermarket.WinForms.Models;
using MiniSupermarket.WinForms.Services;

namespace MiniSupermarket.WinForms
{
    public class FormProductManagement : Form
    {
        private readonly TextBox txtId = UiHelper.Txt(120, 15, 80);
        private readonly TextBox txtBarcode = UiHelper.Txt(120, 50, 220);
        private readonly TextBox txtName = UiHelper.Txt(120, 85, 380);
        private readonly ComboBox cmbCategory = new ComboBox { Left = 120, Top = 120, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown numPrice = UiHelper.Num(640, 15, 150, 1000000000);
        private readonly NumericUpDown numStock = UiHelper.Num(640, 50, 150, 1000000);
        private readonly ComboBox cmbProtocol = new ComboBox { Left = 640, Top = 85, Width = 150 };
        private readonly NumericUpDown numWarranty = UiHelper.Num(640, 120, 150, 120);
        private readonly TextBox txtSearch = UiHelper.Txt(870, 15, 130);
        private readonly Button btnAdd = UiHelper.Btn("Thêm", 120, 165, UiHelper.Green);
        private readonly Button btnUpdate = UiHelper.Btn("Sửa", 220, 165, UiHelper.Orange);
        private readonly Button btnDelete = UiHelper.Btn("Xóa", 320, 165, UiHelper.Red);
        private readonly Button btnClear = UiHelper.Btn("Nhập mới", 420, 165, UiHelper.Gray);
        private readonly Button btnSearch = UiHelper.Btn("Tìm", 870, 50, UiHelper.Blue, 60);
        private readonly Button btnReload = UiHelper.Btn("Tải lại", 935, 50, UiHelper.Gray, 60);
        private readonly DataGridView dgv = UiHelper.Grid();

        public FormProductManagement()
        {
            Text = "Quản lý Sản phẩm";
            Size = new Size(1100, 600);

            cmbProtocol.Items.AddRange(new object[] { "Wi-Fi", "Zigbee", "Bluetooth", "Z-Wave", "Matter" });
            numWarranty.Value = 12;
            txtId.ReadOnly = true;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 215, BackColor = Color.White };
            pnlTop.Controls.AddRange(new Control[]
            {
                UiHelper.Lbl("Mã SP:", 15, 15), txtId,
                UiHelper.Lbl("Mã vạch:", 15, 50), txtBarcode,
                UiHelper.Lbl("Tên sản phẩm:", 15, 85), txtName,
                UiHelper.Lbl("Nhóm hàng:", 15, 120), cmbCategory,
                UiHelper.Lbl("Giá bán (đ):", 540, 15), numPrice,
                UiHelper.Lbl("Tồn kho:", 540, 50), numStock,
                UiHelper.Lbl("Giao thức:", 540, 85), cmbProtocol,
                UiHelper.Lbl("Bảo hành (th):", 540, 120), numWarranty,
                UiHelper.Lbl("Từ khóa:", 810, 15), txtSearch, btnSearch, btnReload,
                btnAdd, btnUpdate, btnDelete, btnClear
            });
            Controls.Add(dgv);
            Controls.Add(pnlTop);

            bool canEdit = SessionManager.InRoles("Admin", "Warehouse");
            btnAdd.Enabled = btnUpdate.Enabled = btnDelete.Enabled = canEdit;

            Load += async (_, _) => { await LoadCategoriesAsync(); await LoadDataAsync(); };
            dgv.SelectionChanged += (_, _) => FillFromSelected();
            btnReload.Click += async (_, _) => { txtSearch.Clear(); await LoadDataAsync(); };
            btnSearch.Click += async (_, _) => await LoadDataAsync(txtSearch.Text);
            btnClear.Click += (_, _) => ClearInputs();
            btnAdd.Click += async (_, _) => await AddAsync();
            btnUpdate.Click += async (_, _) => await UpdateAsync();
            btnDelete.Click += async (_, _) => await DeleteAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var resp = await ApiClientService.GetAuthenticatedClient().GetAsync("api/categories");
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                var cats = await resp.Content.ReadFromJsonAsync<List<Category>>() ?? new List<Category>();
                cmbCategory.DataSource = cats;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryId";
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private async Task LoadDataAsync(string? keyword = null)
        {
            try
            {
                var url = string.IsNullOrWhiteSpace(keyword)
                    ? "api/products"
                    : $"api/products/search?keyword={Uri.EscapeDataString(keyword.Trim())}";
                var resp = await ApiClientService.GetAuthenticatedClient().GetAsync(url);
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }

                var list = await resp.Content.ReadFromJsonAsync<List<Product>>() ?? new List<Product>();
                dgv.DataSource = list;

                if (dgv.Columns["Category"] != null) dgv.Columns["Category"]!.Visible = false;
                if (dgv.Columns["CategoryId"] != null) dgv.Columns["CategoryId"]!.Visible = false;
                if (dgv.Columns["Price"] != null) dgv.Columns["Price"]!.DefaultCellStyle.Format = "N0";
                UiHelper.Header(dgv, "ProductId", "Mã SP");
                UiHelper.Header(dgv, "Barcode", "Mã vạch");
                UiHelper.Header(dgv, "ProductName", "Tên sản phẩm");
                UiHelper.Header(dgv, "Price", "Giá bán (đ)");
                UiHelper.Header(dgv, "StockQuantity", "Tồn kho");
                UiHelper.Header(dgv, "ConnectionProtocol", "Giao thức");
                UiHelper.Header(dgv, "WarrantyMonths", "Bảo hành (tháng)");
                UiHelper.Header(dgv, "CategoryName", "Nhóm hàng");
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private void FillFromSelected()
        {
            if (dgv.CurrentRow?.DataBoundItem is Product p)
            {
                txtId.Text = p.ProductId.ToString();
                txtBarcode.Text = p.Barcode;
                txtName.Text = p.ProductName;
                numPrice.Value = Math.Min(p.Price, numPrice.Maximum);
                numStock.Value = Math.Min(p.StockQuantity, (int)numStock.Maximum);
                cmbProtocol.Text = p.ConnectionProtocol ?? string.Empty;
                numWarranty.Value = Math.Min(p.WarrantyMonths, (int)numWarranty.Maximum);
                cmbCategory.SelectedValue = p.CategoryId;
            }
        }

        private void ClearInputs()
        {
            txtId.Clear(); txtBarcode.Clear(); txtName.Clear();
            numPrice.Value = 0; numStock.Value = 0; numWarranty.Value = 12;
            cmbProtocol.Text = string.Empty;
            dgv.ClearSelection();
            txtBarcode.Focus();
        }

        private Product? BuildProduct(int id = 0)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                UiHelper.Error("Mã vạch và tên sản phẩm không được để trống!");
                return null;
            }
            if (cmbCategory.SelectedValue is not int categoryId)
            {
                UiHelper.Error("Vui lòng chọn nhóm hàng!");
                return null;
            }
            return new Product
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtName.Text.Trim(),
                Price = numPrice.Value,
                StockQuantity = (int)numStock.Value,
                ConnectionProtocol = string.IsNullOrWhiteSpace(cmbProtocol.Text) ? null : cmbProtocol.Text.Trim(),
                WarrantyMonths = (int)numWarranty.Value,
                CategoryId = categoryId
            };
        }

        private async Task AddAsync()
        {
            var body = BuildProduct();
            if (body == null) return;
            try
            {
                var resp = await ApiClientService.GetAuthenticatedClient().PostAsJsonAsync("api/products", body);
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                UiHelper.Info("Thêm sản phẩm thành công!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private async Task UpdateAsync()
        {
            if (!int.TryParse(txtId.Text, out int id)) { UiHelper.Error("Hãy chọn một sản phẩm trên lưới!"); return; }
            var body = BuildProduct(id);
            if (body == null) return;
            try
            {
                var resp = await ApiClientService.GetAuthenticatedClient().PutAsJsonAsync($"api/products/{id}", body);
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                UiHelper.Info("Cập nhật thành công!");
                await LoadDataAsync();
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private async Task DeleteAsync()
        {
            if (!int.TryParse(txtId.Text, out int id)) { UiHelper.Error("Hãy chọn một sản phẩm trên lưới!"); return; }
            if (!UiHelper.Confirm($"Xóa sản phẩm \"{txtName.Text}\"?")) return;
            try
            {
                var resp = await ApiClientService.GetAuthenticatedClient().DeleteAsync($"api/products/{id}");
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                UiHelper.Info("Đã xóa sản phẩm!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }
    }
}
