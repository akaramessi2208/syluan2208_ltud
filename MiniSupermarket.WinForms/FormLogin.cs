using System.Net.Http.Json;
using MiniSupermarket.WinForms.Models;
using MiniSupermarket.WinForms.Services;

namespace MiniSupermarket.WinForms
{
    public class FormLogin : Form
    {
        private readonly TextBox txtUser = UiHelper.Txt(130, 100, 220);
        private readonly TextBox txtPass = UiHelper.Txt(130, 145, 220);
        private readonly Button btnLogin = UiHelper.Btn("Đăng nhập", 130, 195, UiHelper.Blue, 220);

        public FormLogin()
        {
            Text = "Đăng nhập - Siêu thị Mini Smart Home";
            ClientSize = new Size(420, 280);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblTitle = new Label
            {
                Text = "🏠 SMART HOME MART",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 25, Width = 420, Height = 45
            };
            txtPass.UseSystemPasswordChar = true;
            txtUser.Text = "admin01";
            txtPass.Text = "123456";

            Controls.AddRange(new Control[]
            {
                lblTitle,
                UiHelper.Lbl("Tài khoản:", 40, 100), txtUser,
                UiHelper.Lbl("Mật khẩu:", 40, 145), txtPass,
                btnLogin
            });
            AcceptButton = btnLogin;
            btnLogin.Click += BtnLogin_Click;
        }

        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                UiHelper.Error("Vui lòng nhập đầy đủ tài khoản và mật khẩu!");
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                var client = ApiClientService.GetAuthenticatedClient();
                var resp = await client.PostAsJsonAsync("api/auth/login",
                    new { username = txtUser.Text.Trim(), password = txtPass.Text });

                if (!resp.IsSuccessStatusCode)
                {
                    UiHelper.Error(await ApiClientService.ReadErrorAsync(resp));
                    return;
                }

                var result = await resp.Content.ReadFromJsonAsync<LoginResult>();
                if (result == null) { UiHelper.Error("Phản hồi đăng nhập không hợp lệ!"); return; }

                SessionManager.Token = result.Token;
                SessionManager.Username = result.Username;
                SessionManager.FullName = result.FullName;
                SessionManager.Role = result.Role;

                var main = new FormMain();
                main.FormClosed += (_, _) =>
                {
                    if (SessionManager.IsLoggedIn) Close();   // tắt cửa sổ chính bằng nút X -> thoát ứng dụng
                    else { txtPass.Clear(); Show(); }          // bấm Đăng xuất -> quay lại màn hình đăng nhập
                };
                Hide();
                main.Show();
            }
            catch (HttpRequestException)
            {
                UiHelper.Error(UiHelper.ConnectError);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
