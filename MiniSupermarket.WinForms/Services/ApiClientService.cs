using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MiniSupermarket.WinForms.Services
{
    /// <summary>Tạo HttpClient dùng chung, tự gắn "Authorization: Bearer {token}"</summary>
    public static class ApiClientService
    {
        // Nếu Visual Studio cấp port khác cho API, sửa lại hằng số này
        public const string BaseUrl = "https://localhost:7123";

        private static readonly HttpClient _client = CreateClient();

        private static HttpClient CreateClient()
        {
            // Chỉ dùng cho môi trường học tập: chấp nhận chứng chỉ HTTPS phát triển của localhost
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            return new HttpClient(handler) { BaseAddress = new Uri(BaseUrl), Timeout = TimeSpan.FromSeconds(30) };
        }

        public static HttpClient GetAuthenticatedClient()
        {
            _client.DefaultRequestHeaders.Authorization = SessionManager.IsLoggedIn
                ? new AuthenticationHeaderValue("Bearer", SessionManager.Token)
                : null;
            return _client;
        }

        /// <summary>Đọc thông báo lỗi từ phản hồi của API (message / errors / title)</summary>
        public static async Task<string> ReadErrorAsync(HttpResponseMessage resp)
        {
            var body = await resp.Content.ReadAsStringAsync();
            try
            {
                using var doc = JsonDocument.Parse(body);
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                        return m.GetString() ?? body;

                    if (root.TryGetProperty("errors", out var e) && e.ValueKind == JsonValueKind.Object)
                    {
                        var msgs = e.EnumerateObject()
                            .Where(p => p.Value.ValueKind == JsonValueKind.Array)
                            .SelectMany(p => p.Value.EnumerateArray().Select(x => x.GetString()));
                        return string.Join(Environment.NewLine, msgs);
                    }

                    if (root.TryGetProperty("title", out var t) && t.ValueKind == JsonValueKind.String)
                        return t.GetString() ?? body;
                }
            }
            catch (JsonException) { /* phản hồi rỗng hoặc không phải JSON */ }

            return resp.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "Chưa đăng nhập hoặc phiên đăng nhập đã hết hạn (401).",
                HttpStatusCode.Forbidden => "Bạn không có quyền thực hiện thao tác này (403).",
                _ => $"Lỗi {(int)resp.StatusCode}: {body}"
            };
        }
    }
}
