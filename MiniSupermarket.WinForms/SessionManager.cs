using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu phiên làm việc (Token, vai trò) dùng chung cho mọi Form
    public static class SessionManager
    {
        // JWT Token nhận từ Server sau khi đăng nhập thành công
        public static string JwtToken { get; set; } = string.Empty;

        // Vai trò người dùng (Admin / Cashier) để phân quyền giao diện
        public static string CurrentRole { get; set; } = string.Empty;

        // Tên đăng nhập hiện tại (hiển thị trên giao diện)
        public static string Username { get; set; } = string.Empty;

        // Xóa phiên khi đăng xuất
        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            Username = string.Empty;
        }
    }

    // Lớp dịch vụ hỗ trợ gọi API đăng nhập và gọi dữ liệu có đính kèm Bearer Token
    public static class ApiClientService
    {
        // Địa chỉ gốc của Web API. Nếu port API khác 7123 thì chỉ cần sửa ở ĐÚNG MỘT CHỖ này.
        public const string BaseUrl = "https://localhost:7123/api/";

        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };

        // Tạo HttpClient mới đã gắn sẵn Bearer Token vào Header
        public static HttpClient CreateAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl)
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }
            return client;
        }

        // Gọi API đăng nhập, lưu Token + Role vào SessionManager. Trả về false nếu sai tài khoản.
        public static async Task<bool> LoginAsync(string username, string password)
        {
            var loginObj = new { Username = username, Password = password };
            var response = await _client.PostAsJsonAsync("auth/login", loginObj);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonString);
                SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                SessionManager.Username = username;
                return true;
            }
            return false;
        }

        // Gọi API GET bất kỳ có gắn Bearer Token, trả về chuỗi JSON
        public static async Task<string> GetDataWithTokenAsync(string endpoint)
        {
            using var client = CreateAuthenticatedClient();
            var response = await client.GetAsync(endpoint);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                throw new Exception("Phiên làm việc hết hạn hoặc chưa đăng nhập!");
            }
            throw new Exception("Lỗi khi gọi dữ liệu từ Server.");
        }

        // Đọc nội dung lỗi từ response để hiện thông báo dễ hiểu (401, 403, 400 validation, 409...)
        public static async Task<string> ReadErrorAsync(HttpResponseMessage response)
        {
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return "Phiên làm việc hết hạn hoặc chưa đăng nhập!";
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                return "Bạn không có quyền thực hiện thao tác này!";

            try
            {
                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                // 400 từ Data Annotations: có trường "errors" chứa danh sách lỗi từng thuộc tính
                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();
                    foreach (var prop in errors.EnumerateObject())
                    {
                        foreach (var m in prop.Value.EnumerateArray())
                        {
                            var text = m.GetString();
                            if (!string.IsNullOrEmpty(text)) messages.Add("- " + text);
                        }
                    }
                    if (messages.Count > 0) return string.Join(Environment.NewLine, messages);
                }

                // Các lỗi tự trả về dạng { message = "..." } (404, 409...)
                if (root.TryGetProperty("message", out var msg))
                    return msg.GetString() ?? "Có lỗi xảy ra!";
            }
            catch
            {
                // Nội dung không phải JSON thì bỏ qua, dùng thông báo mặc định bên dưới
            }
            return $"Lỗi từ Server (mã {(int)response.StatusCode}).";
        }
    }
}
