using System.Net.Http.Json;
using MiniSupermarket.WinForms.Models;
using MiniSupermarket.WinForms.Services;

namespace MiniSupermarket.WinForms
{
    public class FormCustomerManagement : Form
    {
        private readonly TextBox txtId = UiHelper.Txt(120, 15, 80);
        private readonly TextBox txtName = UiHelper.Txt(120, 50, 300);
        private readonly TextBox txtPhone = UiHelper.Txt(120, 85, 300);
        private readonly TextBox txtAddress = UiHelper.Txt(120, 120, 300);
        private readonly NumericUpDown numPoints = UiHelper.Num(540, 50, 120, 1000000);
        private readonly ComboBox cmbRank = new ComboBox { Left = 540, Top = 85, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtSearch = UiHelper.Txt(740, 15, 160);
        private readonly Button btnAdd = UiHelper.Btn("Thêm", 120, 160, UiHelper.Green);
        private readonly Button btnUpdate = UiHelper.Btn("Sửa", 220, 160, UiHelper.Orange);
        private readonly Button btnDelete = UiHelper.Btn("Xóa", 320, 160, UiHelper.Red);
        private readonly Button btnClear = UiHelper.Btn("Nhập mới", 420, 160, UiHelper.Gray);
        private readonly Button btnSearch = UiHelper.Btn("Tìm kiếm", 910, 12, UiHelper.Blue, 80);
        private readonly Button btnReload = UiHelper.Btn("Tải lại", 910, 50, UiHelper.Gray, 80);
        private readonly DataGridView dgv = UiHelper.Grid();

        public FormCustomerManagement()
        {
            Text = "Quản lý Khách hàng";
            Size = new Size(1000, 600);

            cmbRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cmbRank.SelectedIndex = 0;
            txtId.ReadOnly = true;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 210, BackColor = Color.White };
            pnlTop.Controls.AddRange(new Control[]
            {
                UiHelper.Lbl("Mã KH:", 15, 15), txtId,
                UiHelper.Lbl("Họ tên:", 15, 50), txtName,
                UiHelper.Lbl("Số điện thoại:", 15, 85), txtPhone,
                UiHelper.Lbl("Địa chỉ:", 15, 120), txtAddress,
                UiHelper.Lbl("Điểm thưởng:", 450, 50), numPoints,
                UiHelper.Lbl("Hạng thẻ:", 450, 85), cmbRank,
                UiHelper.Lbl("Tên / SĐT:", 670, 15), txtSearch, btnSearch, btnReload,
                btnAdd, btnUpdate, btnDelete, btnClear
            });
            Controls.Add(dgv);
            Controls.Add(pnlTop);

            // Thu ngân bị khóa nút Xóa (API cũng trả 403 nếu cố tình gọi)
            btnDelete.Enabled = SessionManager.IsAdmin;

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
                    ? "api/customers"
                    : $"api/customers/search?keyword={Uri.EscapeDataString(keyword.Trim())}";
                var resp = await ApiClientService.GetAuthenticatedClient().GetAsync(url);
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }

                var list = await resp.Content.ReadFromJsonAsync<List<Customer>>() ?? new List<Customer>();
                dgv.DataSource = list;
                UiHelper.Header(dgv, "CustomerId", "Mã KH");
                UiHelper.Header(dgv, "CustomerName", "Họ tên");
                UiHelper.Header(dgv, "PhoneNumber", "Số điện thoại");
                UiHelper.Header(dgv, "Address", "Địa chỉ");
                UiHelper.Header(dgv, "RewardPoints", "Điểm thưởng");
                UiHelper.Header(dgv, "MembershipRank", "Hạng thẻ");
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private void FillFromSelected()
        {
            if (dgv.CurrentRow?.DataBoundItem is Customer c)
            {
                txtId.Text = c.CustomerId.ToString();
                txtName.Text = c.CustomerName;
                txtPhone.Text = c.PhoneNumber;
                txtAddress.Text = c.Address ?? string.Empty;
                numPoints.Value = c.RewardPoints;
                cmbRank.SelectedItem = c.MembershipRank;
            }
        }

        private void ClearInputs()
        {
            txtId.Clear(); txtName.Clear(); txtPhone.Clear(); txtAddress.Clear();
            numPoints.Value = 0; cmbRank.SelectedIndex = 0;
            dgv.ClearSelection();
            txtName.Focus();
        }

        private Customer BuildCustomer(int id = 0) => new Customer
        {
            CustomerId = id,
            CustomerName = txtName.Text.Trim(),
            PhoneNumber = txtPhone.Text.Trim(),
            Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
            RewardPoints = (int)numPoints.Value,
            MembershipRank = cmbRank.SelectedItem?.ToString() ?? "Chuẩn"
        };

        private async Task AddAsync()
        {
            try
            {
                var resp = await ApiClientService.GetAuthenticatedClient().PostAsJsonAsync("api/customers", BuildCustomer());
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                UiHelper.Info("Thêm khách hàng thành công!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private async Task UpdateAsync()
        {
            if (!int.TryParse(txtId.Text, out int id)) { UiHelper.Error("Hãy chọn một khách hàng trên lưới!"); return; }
            try
            {
                var resp = await ApiClientService.GetAuthenticatedClient().PutAsJsonAsync($"api/customers/{id}", BuildCustomer(id));
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                UiHelper.Info("Cập nhật thành công!");
                await LoadDataAsync();
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }

        private async Task DeleteAsync()
        {
            if (!int.TryParse(txtId.Text, out int id)) { UiHelper.Error("Hãy chọn một khách hàng trên lưới!"); return; }
            if (!UiHelper.Confirm($"Xóa khách hàng \"{txtName.Text}\"?")) return;
            try
            {
                var resp = await ApiClientService.GetAuthenticatedClient().DeleteAsync($"api/customers/{id}");
                if (!resp.IsSuccessStatusCode) { UiHelper.Error(await ApiClientService.ReadErrorAsync(resp)); return; }
                UiHelper.Info("Đã xóa khách hàng!");
                await LoadDataAsync();
                ClearInputs();
            }
            catch (HttpRequestException) { UiHelper.Error(UiHelper.ConnectError); }
        }
    }
}
