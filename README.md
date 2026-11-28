# MiniSupermarket_2124110210

Hệ thống quản lý danh mục siêu thị mini xây dựng trên **.NET 9.0**, gồm hai project chính kết nối qua REST API:

- **MiniSupermarket.API**: ASP.NET Core Web API cung cấp các endpoint CRUD cho tài nguyên Categories (`https://localhost:7094/api/Categories`).
- **MiniSupermarket.WinForms**: Ứng dụng Windows Forms (`net9.0-windows`) với `FormCategoryManagement` gọi API qua `HttpClient` để xem, thêm, sửa và xóa danh mục.

## Cấu trúc solution
- `MiniSupermarket.API`: Controllers, Models, `Program.cs`, cấu hình ứng dụng.
- `MiniSupermarket.WinForms`: `FormCategoryManagement`, `Form1`, `Models`, giao diện và xử lý gọi Web API.
- `Models`: Các lớp mô hình dữ liệu danh mục.

## Hướng dẫn chạy nhanh
1. Mở solution `MiniSupermarket_2124110210` bằng Visual Studio.
2. Chạy project **MiniSupermarket.API** (mặc định tại `https://localhost:7094`).
3. Chạy project **MiniSupermarket.WinForms** và thao tác CRUD trên `FormCategoryManagement`.

## Git & Repository
- Repository: `https://github.com/akaramessi2208/syluan2208_ltud.git`
- Nhánh làm việc: `luandzaik12_ltud`
```

---

### Đưa lên nhánh `luandzaik12_ltud`

1. Lưu nội dung trên vào file `README.md` tại thư mục `D:\syluan2208_ltud`[cite: 14].
2. Mở terminal tại `D:\syluan2208_ltud` và chạy:
   ```bash
   git add README.md
   git commit -m "Add README for MiniSupermarket_2124110210"
   git push