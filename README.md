# Mini-SuperMarket-SmartHome

**Hệ thống Quản lý Bán lẻ kết hợp Entity Framework Core – Siêu thị Mini Đồ gia đình thông minh (Smart Home)**

Đề tài: *Nghiên cứu và Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ sử dụng .NET Core Web API.*

Bài thực hành Buổi 1 → Buổi 4 – Lập trình Ứng dụng .NET Core (Backend Web API + WinForms Client).

- **Buổi 1:** CRUD Nhóm hàng (Web API + WinForms, `HttpClient`).
- **Buổi 2:** Bảo mật **JWT** & phân quyền Admin / Cashier / Warehouse, Data Annotations.
- **Buổi 3:** **SQL Server + Entity Framework Core Code-First**, **Migrations**, **Data Seeding**, truy vấn **LINQ async/await**.
- **Buổi 4:** Giao diện **Shell** (Sidebar + vùng nội dung), điều hướng phân quyền theo vai trò.

## Cấu trúc Solution

| Project | Mô tả |
| --- | --- |
| `MiniSupermarket.API` | ASP.NET Core Web API (.NET 8, Controllers + Swagger, JWT Bearer, **EF Core + SQL Server**) |
| `MiniSupermarket.WinForms` | Windows Forms App (.NET 8) gọi API bằng `HttpClient` + `System.Net.Http.Json` |

Thư mục chính trong `MiniSupermarket.API`:

| Thư mục / tệp | Nội dung |
| --- | --- |
| `Models/` | `User`, `Category`, `Product`, `Customer`, `Order`, `OrderDetail`, `LoginRequest` |
| `Data/SupermarketDbContext.cs` | `DbContext`, Unique Index, Fluent API (khóa ngoại `Restrict`) |
| `Data/SeedData.cs` | Dữ liệu mồi cho cả 6 bảng |
| `Migrations/` | Mã Migration do EF Core sinh ra (tạo bằng `Add-Migration`) |
| `Controllers/` | `AuthController`, `CategoriesController`, `ProductsController`, `CustomersController` |
| `appsettings.json` | Chuỗi kết nối `DefaultConnection` và khóa JWT |

Thư mục chính trong `MiniSupermarket.WinForms`:

| Tệp | Nội dung |
| --- | --- |
| `FormLogin.cs` | Màn hình đăng nhập (khởi chạy đầu tiên) |
| `FormMain.cs` | Khung Shell: Sidebar + vùng nội dung, ẩn/hiện chức năng theo vai trò |
| `FormCategoryManagement.cs`, `FormProductManagement.cs`, `FormCustomerManagement.cs` | Thêm / Sửa / Xóa / Tìm kiếm / Tải lại |
| `Services/SessionManager.cs`, `Services/ApiClientService.cs` | Lưu Token + vai trò; tạo `HttpClient` gắn `Authorization: Bearer ...` |
| `Models/` | Lớp dữ liệu phía Client |

## Cơ sở dữ liệu SQL Server

CSDL: **`SmartHomeMartDb`** – tạo bằng EF Core Code-First, gồm 6 bảng: `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`.

| Bảng | Cột chính | Ghi chú |
| --- | --- | --- |
| `Users` | `UserId`, `Username` **duy nhất**, `PasswordHash`, `FullName`, `Role`, `IsActive` | 15 tài khoản mẫu |
| `Categories` | `CategoryId`, `CategoryName` **duy nhất**, `Description` | 15 nhóm thiết bị Smart Home |
| `Products` | `ProductId`, `Barcode` **duy nhất**, `ProductName`, `Price` DECIMAL(18,2), `StockQuantity`, `ConnectionProtocol`, `WarrantyMonths`, `CategoryId` (FK) | 30 sản phẩm; không cho xóa nhóm còn sản phẩm |
| `Customers` | `CustomerId`, `CustomerName`, `PhoneNumber` **duy nhất**, `Address`, `RewardPoints`, `MembershipRank` | 15 khách (Id = 1 là khách lẻ) |
| `Orders` | `OrderId`, `OrderCode` **duy nhất**, `CreatedDate`, `CustomerId` (FK), `CashierUsername`, `TotalItems`, `FinalAmount`, `RewardPoints` | 18 hóa đơn mẫu |
| `OrderDetails` | `OrderDetailId`, `OrderId` (FK), `ProductId` (FK), `Quantity`, `UnitPrice`, `LineTotal` | 34 dòng chi tiết |

**Nhóm hàng Smart Home (15):** Đèn thông minh · Ổ cắm & Công tắc · Camera an ninh · Khóa cửa · Cảm biến · Hub điều khiển · Loa & Trợ lý ảo · Điều hòa & Quạt · Rèm tự động · Robot hút bụi · Chuông cửa có hình · Máy lọc không khí · Thiết bị bếp · Wi-Fi & Mesh · Phụ kiện & Pin.

### Gói NuGet (project `MiniSupermarket.API`)

`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.AspNetCore.Authentication.JwtBearer`, `Swashbuckle.AspNetCore` (đã khai báo sẵn trong `.csproj`). Nếu lỗi cache: `dotnet nuget locals all --clear`.

### Chuỗi kết nối (`appsettings.json`)

```
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=SmartHomeMartDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

| Tình huống | Giá trị `Server` / xác thực |
| --- | --- |
| SQL Server Express | `Server=.\SQLEXPRESS;...;Trusted_Connection=True;...` |
| LocalDB (đi kèm Visual Studio) | `Server=(localdb)\MSSQLLocalDB;...;Trusted_Connection=True;...` |
| Máy phòng thực hành (tài khoản `sa`) | `Server=.;Database=SmartHomeMartDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True` |

### Tạo CSDL bằng EF Core Migrations

Mở **Tools → NuGet Package Manager → Package Manager Console**, đặt **Default project = `MiniSupermarket.API`**, chạy lần lượt:

```
Add-Migration InitialCreateDatabase
Update-Database
```

- Nếu Console báo lỗi do nhiều Startup Project, thêm `-StartupProject MiniSupermarket.API`.
- Mở **SSMS** → CSDL `SmartHomeMartDb` để đối soát 6 bảng và dữ liệu mồi.
- Nhớ **commit cả thư mục `Migrations/`** lên GitHub.

## Chức năng

- **Nhóm hàng:** `GET /api/categories`, `/{id}`, `/search?keyword=`, `POST`, `PUT /{id}`, `DELETE /{id}` (xóa nhóm còn sản phẩm → `409 Conflict`).
- **Sản phẩm:** tương tự, thêm `GET /api/products/barcode/{barcode}`; dùng `.Include(...)` (Eager Loading) lấy nhóm hàng; trùng mã vạch → `409`; sản phẩm đã có trong hóa đơn không được xóa (`409`).
- **Khách hàng:** tìm theo **Tên hoặc Số điện thoại**; trùng SĐT → `409`; khách đã có hóa đơn không được xóa (`409`).
- **WinForms:** `FormLogin` → `FormMain` (Shell) → các form quản lý. Dữ liệu lưu vĩnh viễn trong SQL Server.

## Bảo mật JWT & Phân quyền

- **`AuthController`**: `POST /api/auth/login` kiểm tra tài khoản trong bảng `Users`, cấp JWT (HS256, hạn 2 giờ, claim Name + Role).
- Cấu hình JWT trong `Program.cs` (`AddJwtBearer`, `UseAuthentication()` trước `UseAuthorization()`); khóa bí mật ở `JwtSettings:Secret`. Swagger có nút **Authorize** (dán Token).

| Vai trò | Quyền |
| --- | --- |
| `Admin` | Toàn quyền |
| `Cashier` | Khách hàng (không được xóa), khu POS |
| `Warehouse` | Thêm / sửa / xóa Nhóm hàng và Sản phẩm |

Tài khoản mẫu (mật khẩu đều là `123456`): `admin01`, `admin02`, `cashier01`…`cashier06`, `ware01`…`ware05`, `admin_backup`, `supervisor`.

## Kịch bản kiểm thử

### Swagger UI

| Kịch bản | Kết quả mong đợi |
| --- | --- |
| `GET /api/categories` khi chưa có Token | `401 Unauthorized` |
| Đăng nhập `cashier01`, `GET /api/categories/staff-pos` | `200 OK` |
| Đăng nhập `cashier01`, `GET /api/categories/admin-dashboard` | `403 Forbidden` |
| Đăng nhập `admin01`, `GET /api/categories/admin-dashboard` | `200 OK` |
| `cashier01` gọi `POST /api/categories` | `403 Forbidden` |
| `ware01` gọi `GET /api/customers` | `403 Forbidden` |
| `POST /api/customers` với SĐT `12345` hoặc `rewardPoints = -10` | `400 BadRequest` kèm thông báo lỗi |
| `POST /api/customers` trùng SĐT đã có | `409 Conflict` |
| `GET /api/products/barcode/{mã vạch có sẵn}` | `200 OK` kèm nhóm hàng |
| `cashier01` gọi `DELETE /api/customers/{id}` | `403 Forbidden` |
| `DELETE /api/categories/1` (nhóm còn sản phẩm) | `409 Conflict` |

### WinForms

1. Đăng nhập `cashier01` → chỉ thấy **POS** và **Khách hàng**; nút **Xóa** khách hàng bị khóa.
2. Đăng nhập `ware01` → chỉ thấy **Danh mục** và **Sản phẩm**.
3. Đăng nhập `admin01` → thấy đủ menu, đủ quyền Thêm / Sửa / Xóa / Tìm kiếm.
4. Thêm / Sửa / Xóa một sản phẩm → tắt hẳn WinForms lẫn API, chạy lại → dữ liệu vẫn còn nguyên.

## Yêu cầu

- Visual Studio 2022 (workload *ASP.NET and web development* và *.NET desktop development*)
- .NET 8 SDK, Windows (WinForms)
- Microsoft SQL Server (Express / LocalDB / Developer) và SSMS

## Cách chạy

1. Mở `Mini-SuperMarket-SmartHome.sln` bằng Visual Studio 2022.
2. Chỉnh chuỗi kết nối trong `MiniSupermarket.API/appsettings.json`, rồi chạy `Add-Migration InitialCreateDatabase` và `Update-Database` (nếu `Migrations/` đã có sẵn thì chỉ cần `Update-Database`).
3. Chuột phải Solution → **Configure Startup Projects…** → **Multiple startup projects**, đặt `MiniSupermarket.API` (Start) và `MiniSupermarket.WinForms` (Start), API ở trên.
4. Swagger UI: `https://localhost:7123/swagger`. Nếu Visual Studio cấp port khác, sửa hằng `BaseUrl` trong `Services/ApiClientService.cs`.

## Định hướng các buổi tiếp theo

- `OrdersController` + màn hình **POS** (quét mã vạch, giỏ hàng, tính tiền, trừ tồn kho, cộng điểm thưởng).
- Báo cáo doanh thu, quản trị tài khoản (băm mật khẩu BCrypt).

## Thông tin sinh viên

- Họ tên sinh viên: *(điền họ tên)*
- Mã sinh viên: *(điền MSSV)*
- Lớp học phần: *(điền lớp)*
