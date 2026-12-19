using System;
using MiniSupermarket.API.Models;
using Microsoft.EntityFrameworkCore;

namespace MiniSupermarket.API.Data
{
    /// <summary>
    /// Dữ liệu mồi (Data Seeding) cho CSDL Siêu thị Mini Đồ gia đình thông minh (Smart Home).
    /// Mỗi bảng tối thiểu 15 dòng. Dữ liệu giá/tồn kho chỉ mang tính minh họa cho đồ án.
    /// LƯU Ý: HasData yêu cầu giá trị cố định, nên ngày giờ hóa đơn dùng new DateTime(...) thay vì DateTime.Now.
    /// </summary>
    public static class SeedData
    {
        public static void Apply(ModelBuilder modelBuilder)
        {
            // 1. USERS (15 tài khoản - mật khẩu mẫu 123456 theo bài giảng Buổi 4; nên băm BCrypt khi hoàn thiện)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", PasswordHash = "123456", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "admin02", PasswordHash = "123456", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", PasswordHash = "123456", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", PasswordHash = "123456", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", PasswordHash = "123456", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", PasswordHash = "123456", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", PasswordHash = "123456", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "ware01", PasswordHash = "123456", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true },
                new User { UserId = 9, Username = "ware02", PasswordHash = "123456", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 10, Username = "ware03", PasswordHash = "123456", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "ware04", PasswordHash = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "admin_backup", PasswordHash = "123456", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true },
                new User { UserId = 13, Username = "cashier06", PasswordHash = "123456", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "ware05", PasswordHash = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "supervisor", PasswordHash = "123456", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true }
            );

            // 2. CATEGORIES (15 nhóm thiết bị Smart Home)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Đèn thông minh", Description = "Bóng đèn LED, dải đèn RGB, đèn ngủ điều khiển qua app" },
                new Category { CategoryId = 2, CategoryName = "Ổ cắm & Công tắc thông minh", Description = "Ổ cắm hẹn giờ, công tắc cảm ứng, đo điện năng" },
                new Category { CategoryId = 3, CategoryName = "Camera an ninh", Description = "Camera trong nhà, ngoài trời, quay 360 độ" },
                new Category { CategoryId = 4, CategoryName = "Khóa cửa thông minh", Description = "Khóa vân tay, mã số, thẻ từ, mở bằng điện thoại" },
                new Category { CategoryId = 5, CategoryName = "Cảm biến thông minh", Description = "Cảm biến cửa, chuyển động, khói, rò rỉ nước, nhiệt ẩm" },
                new Category { CategoryId = 6, CategoryName = "Trung tâm điều khiển (Hub)", Description = "Gateway Zigbee, Matter, điều khiển hồng ngoại" },
                new Category { CategoryId = 7, CategoryName = "Loa & Trợ lý ảo", Description = "Loa thông minh, màn hình thông minh điều khiển giọng nói" },
                new Category { CategoryId = 8, CategoryName = "Điều hòa & Quạt thông minh", Description = "Remote IR thông minh, quạt đứng, quạt trần điều khiển app" },
                new Category { CategoryId = 9, CategoryName = "Rèm cửa tự động", Description = "Động cơ rèm, rèm cuốn thông minh" },
                new Category { CategoryId = 10, CategoryName = "Robot hút bụi & Lau nhà", Description = "Robot định vị lidar, lau nhà tự động" },
                new Category { CategoryId = 11, CategoryName = "Chuông cửa có hình", Description = "Chuông cửa camera, màn hình trong nhà" },
                new Category { CategoryId = 12, CategoryName = "Máy lọc không khí", Description = "Máy lọc không khí có cảm biến bụi mịn PM2.5" },
                new Category { CategoryId = 13, CategoryName = "Thiết bị bếp thông minh", Description = "Nồi chiên không dầu, nồi cơm, ấm đun kết nối Wi-Fi" },
                new Category { CategoryId = 14, CategoryName = "Thiết bị mạng Wi-Fi & Mesh", Description = "Router Wi-Fi 6, bộ phát mesh, bộ mở rộng sóng" },
                new Category { CategoryId = 15, CategoryName = "Phụ kiện & Pin", Description = "Pin cảm biến, cáp, đế gắn, adapter nguồn" }
            );

            // 3. PRODUCTS (30 thiết bị, mỗi nhóm 2 sản phẩm)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8930600000137", ProductName = "Bóng đèn LED Wi-Fi RGB 9W", Price = 149000m, StockQuantity = 120, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8930600000274", ProductName = "Dải đèn LED RGB thông minh 5m", Price = 289000m, StockQuantity = 80, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "8930600000411", ProductName = "Ổ cắm thông minh Wi-Fi 16A có đo điện năng", Price = 199000m, StockQuantity = 150, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 2 },
                new Product { ProductId = 4, Barcode = "8930600000548", ProductName = "Công tắc cảm ứng thông minh 2 nút", Price = 329000m, StockQuantity = 90, ConnectionProtocol = "Zigbee", WarrantyMonths = 24, CategoryId = 2 },
                new Product { ProductId = 5, Barcode = "8930600000685", ProductName = "Camera Wi-Fi trong nhà 2K xoay 360", Price = 499000m, StockQuantity = 70, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 3 },
                new Product { ProductId = 6, Barcode = "8930600000822", ProductName = "Camera ngoài trời chống nước IP66 có đèn", Price = 899000m, StockQuantity = 45, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 18, CategoryId = 3 },
                new Product { ProductId = 7, Barcode = "8930600000959", ProductName = "Khóa cửa vân tay thông minh 5 trong 1", Price = 3990000m, StockQuantity = 25, ConnectionProtocol = "Bluetooth", WarrantyMonths = 24, CategoryId = 4 },
                new Product { ProductId = 8, Barcode = "8930600001096", ProductName = "Khóa cửa mã số & thẻ từ cho căn hộ", Price = 2890000m, StockQuantity = 30, ConnectionProtocol = "Bluetooth", WarrantyMonths = 24, CategoryId = 4 },
                new Product { ProductId = 9, Barcode = "8930600001233", ProductName = "Cảm biến cửa từ không dây", Price = 169000m, StockQuantity = 200, ConnectionProtocol = "Zigbee", WarrantyMonths = 12, CategoryId = 5 },
                new Product { ProductId = 10, Barcode = "8930600001370", ProductName = "Cảm biến chuyển động PIR", Price = 189000m, StockQuantity = 160, ConnectionProtocol = "Zigbee", WarrantyMonths = 12, CategoryId = 5 },
                new Product { ProductId = 11, Barcode = "8930600001507", ProductName = "Hub trung tâm đa giao thức Zigbee/Matter", Price = 790000m, StockQuantity = 55, ConnectionProtocol = "Zigbee", WarrantyMonths = 24, CategoryId = 6 },
                new Product { ProductId = 12, Barcode = "8930600001644", ProductName = "Bộ điều khiển hồng ngoại vạn năng Wi-Fi", Price = 259000m, StockQuantity = 110, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 6 },
                new Product { ProductId = 13, Barcode = "8930600001781", ProductName = "Loa thông minh trợ lý giọng nói tiếng Việt", Price = 1290000m, StockQuantity = 40, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 7 },
                new Product { ProductId = 14, Barcode = "8930600001918", ProductName = "Màn hình thông minh 8 inch điều khiển nhà", Price = 2490000m, StockQuantity = 20, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 7 },
                new Product { ProductId = 15, Barcode = "8930600002055", ProductName = "Quạt đứng thông minh điều khiển app", Price = 1890000m, StockQuantity = 35, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 24, CategoryId = 8 },
                new Product { ProductId = 16, Barcode = "8930600002192", ProductName = "Remote điều hòa thông minh IR", Price = 229000m, StockQuantity = 130, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 8 },
                new Product { ProductId = 17, Barcode = "8930600002329", ProductName = "Động cơ rèm tự động cho ray rèm có sẵn", Price = 1590000m, StockQuantity = 38, ConnectionProtocol = "Zigbee", WarrantyMonths = 24, CategoryId = 9 },
                new Product { ProductId = 18, Barcode = "8930600002466", ProductName = "Rèm cuốn thông minh chống nắng", Price = 2190000m, StockQuantity = 22, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 24, CategoryId = 9 },
                new Product { ProductId = 19, Barcode = "8930600002603", ProductName = "Robot hút bụi lidar kèm lau nhà", Price = 6990000m, StockQuantity = 18, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 24, CategoryId = 10 },
                new Product { ProductId = 20, Barcode = "8930600002740", ProductName = "Robot hút bụi cơ bản định vị gyro", Price = 3490000m, StockQuantity = 28, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 24, CategoryId = 10 },
                new Product { ProductId = 21, Barcode = "8930600002877", ProductName = "Chuông cửa camera pin sạc", Price = 1190000m, StockQuantity = 42, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 11 },
                new Product { ProductId = 22, Barcode = "8930600003014", ProductName = "Bộ chuông cửa màn hình trong nhà 7 inch", Price = 2690000m, StockQuantity = 16, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 24, CategoryId = 11 },
                new Product { ProductId = 23, Barcode = "8930600003151", ProductName = "Máy lọc không khí phòng 30m2", Price = 2990000m, StockQuantity = 26, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 24, CategoryId = 12 },
                new Product { ProductId = 24, Barcode = "8930600003288", ProductName = "Máy lọc không khí mini để bàn", Price = 1190000m, StockQuantity = 48, ConnectionProtocol = "Bluetooth", WarrantyMonths = 12, CategoryId = 12 },
                new Product { ProductId = 25, Barcode = "8930600003425", ProductName = "Nồi chiên không dầu 5L kết nối app", Price = 1990000m, StockQuantity = 33, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 24, CategoryId = 13 },
                new Product { ProductId = 26, Barcode = "8930600003562", ProductName = "Ấm đun nước thông minh giữ nhiệt", Price = 890000m, StockQuantity = 50, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 12, CategoryId = 13 },
                new Product { ProductId = 27, Barcode = "8930600003699", ProductName = "Router Wi-Fi 6 AX1800", Price = 990000m, StockQuantity = 60, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 36, CategoryId = 14 },
                new Product { ProductId = 28, Barcode = "8930600003836", ProductName = "Bộ phát Wi-Fi Mesh 2 trạm", Price = 1890000m, StockQuantity = 32, ConnectionProtocol = "Wi-Fi", WarrantyMonths = 36, CategoryId = 14 },
                new Product { ProductId = 29, Barcode = "8930600003973", ProductName = "Pin CR2450 cho cảm biến (vỉ 2 viên)", Price = 39000m, StockQuantity = 400, ConnectionProtocol = null, WarrantyMonths = 6, CategoryId = 15 },
                new Product { ProductId = 30, Barcode = "8930600004110", ProductName = "Đế gắn tường & chân đế camera", Price = 79000m, StockQuantity = 180, ConnectionProtocol = null, WarrantyMonths = 6, CategoryId = 15 }
            );

            // 4. CUSTOMERS (15 khách; Id = 1 là khách lẻ dùng cho hóa đơn không tích điểm)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Khách lẻ (không tích điểm)", PhoneNumber = "0000000000", Address = null, RewardPoints = 0, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 2, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901234501", Address = "12 Lê Lợi, Q.1, TP.HCM", RewardPoints = 704, MembershipRank = "Bạc" },
                new Customer { CustomerId = 3, CustomerName = "Trần Thị Bình", PhoneNumber = "0901234502", Address = "45 Nguyễn Huệ, Q.1, TP.HCM", RewardPoints = 2367, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 4, CustomerName = "Lê Hoàng Cường", PhoneNumber = "0901234503", Address = "88 Cách Mạng Tháng 8, Q.3, TP.HCM", RewardPoints = 263, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 5, CustomerName = "Phạm Minh Dũng", PhoneNumber = "0901234504", Address = "23 Điện Biên Phủ, Bình Thạnh, TP.HCM", RewardPoints = 3665, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 6, CustomerName = "Hoàng Thu Hà", PhoneNumber = "0901234505", Address = "101 Phan Xích Long, Phú Nhuận, TP.HCM", RewardPoints = 128, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 7, CustomerName = "Vũ Đức Huy", PhoneNumber = "0901234506", Address = "67 Võ Văn Tần, Q.3, TP.HCM", RewardPoints = 698, MembershipRank = "Bạc" },
                new Customer { CustomerId = 8, CustomerName = "Đỗ Ngọc Lan", PhoneNumber = "0901234507", Address = "15 Nguyễn Trãi, Q.5, TP.HCM", RewardPoints = 1399, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Ngô Quốc Khánh", PhoneNumber = "0901234508", Address = "9 Hoàng Văn Thụ, Tân Bình, TP.HCM", RewardPoints = 401, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Bùi Thanh Mai", PhoneNumber = "0901234509", Address = "34 Lý Thường Kiệt, Q.10, TP.HCM", RewardPoints = 908, MembershipRank = "Bạc" },
                new Customer { CustomerId = 11, CustomerName = "Dương Anh Tuấn", PhoneNumber = "0901234510", Address = "56 Quang Trung, Gò Vấp, TP.HCM", RewardPoints = 211, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Gia Bảo", PhoneNumber = "0901234511", Address = "78 Nguyễn Văn Linh, Q.7, TP.HCM", RewardPoints = 2468, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 13, CustomerName = "Đặng Phương Thảo", PhoneNumber = "0901234512", Address = "20 Phạm Văn Đồng, Thủ Đức, TP.HCM", RewardPoints = 507, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Trương Hải Đăng", PhoneNumber = "0901234513", Address = "5 Lũy Bán Bích, Tân Phú, TP.HCM", RewardPoints = 1368, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Mai Kim Ngân", PhoneNumber = "0901234514", Address = "41 Trường Chinh, Q.12, TP.HCM", RewardPoints = 438, MembershipRank = "Chuẩn" }
            );

            // 5. ORDERS (18 hóa đơn). Quy ước điểm thưởng: 10.000đ = 1 điểm
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "HD20261201-001", CreatedDate = new DateTime(2026, 12, 1, 10, 13, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 5, FinalAmount = 845000m, RewardPoints = 84 },
                new Order { OrderId = 2, OrderCode = "HD20261201-002", CreatedDate = new DateTime(2026, 12, 1, 11, 26, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 1, FinalAmount = 3990000m, RewardPoints = 399 },
                new Order { OrderId = 3, OrderCode = "HD20261202-003", CreatedDate = new DateTime(2026, 12, 2, 12, 39, 0), CustomerId = 1, CashierUsername = "cashier03", TotalItems = 5, FinalAmount = 755000m, RewardPoints = 0 },
                new Order { OrderId = 4, OrderCode = "HD20261202-004", CreatedDate = new DateTime(2026, 12, 2, 13, 52, 0), CustomerId = 4, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 538000m, RewardPoints = 53 },
                new Order { OrderId = 5, OrderCode = "HD20261203-005", CreatedDate = new DateTime(2026, 12, 3, 14, 5, 0), CustomerId = 5, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 7780000m, RewardPoints = 778 },
                new Order { OrderId = 6, OrderCode = "HD20261203-006", CreatedDate = new DateTime(2026, 12, 3, 15, 18, 0), CustomerId = 6, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 488000m, RewardPoints = 48 },
                new Order { OrderId = 7, OrderCode = "HD20261204-007", CreatedDate = new DateTime(2026, 12, 4, 16, 31, 0), CustomerId = 7, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 1588000m, RewardPoints = 158 },
                new Order { OrderId = 8, OrderCode = "HD20261204-008", CreatedDate = new DateTime(2026, 12, 4, 17, 44, 0), CustomerId = 8, CashierUsername = "cashier02", TotalItems = 1, FinalAmount = 2990000m, RewardPoints = 299 },
                new Order { OrderId = 9, OrderCode = "HD20261205-009", CreatedDate = new DateTime(2026, 12, 5, 9, 57, 0), CustomerId = 9, CashierUsername = "cashier03", TotalItems = 4, FinalAmount = 716000m, RewardPoints = 71 },
                new Order { OrderId = 10, OrderCode = "HD20261205-010", CreatedDate = new DateTime(2026, 12, 5, 10, 10, 0), CustomerId = 10, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 1880000m, RewardPoints = 188 },
                new Order { OrderId = 11, OrderCode = "HD20261206-011", CreatedDate = new DateTime(2026, 12, 6, 11, 23, 0), CustomerId = 11, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 618000m, RewardPoints = 61 },
                new Order { OrderId = 12, OrderCode = "HD20261206-012", CreatedDate = new DateTime(2026, 12, 6, 12, 36, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 3680000m, RewardPoints = 368 },
                new Order { OrderId = 13, OrderCode = "HD20261207-013", CreatedDate = new DateTime(2026, 12, 7, 13, 49, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 3880000m, RewardPoints = 0 },
                new Order { OrderId = 14, OrderCode = "HD20261207-014", CreatedDate = new DateTime(2026, 12, 7, 14, 2, 0), CustomerId = 13, CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 978000m, RewardPoints = 97 },
                new Order { OrderId = 15, OrderCode = "HD20261208-015", CreatedDate = new DateTime(2026, 12, 8, 15, 15, 0), CustomerId = 14, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 4080000m, RewardPoints = 408 },
                new Order { OrderId = 16, OrderCode = "HD20261208-016", CreatedDate = new DateTime(2026, 12, 8, 16, 28, 0), CustomerId = 15, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 3780000m, RewardPoints = 378 },
                new Order { OrderId = 17, OrderCode = "HD20261209-017", CreatedDate = new DateTime(2026, 12, 9, 17, 41, 0), CustomerId = 3, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 6180000m, RewardPoints = 618 },
                new Order { OrderId = 18, OrderCode = "HD20261209-018", CreatedDate = new DateTime(2026, 12, 9, 9, 54, 0), CustomerId = 5, CashierUsername = "cashier06", TotalItems = 5, FinalAmount = 4377000m, RewardPoints = 437 }
            );

            // 6. ORDER DETAILS (34 dòng chi tiết; LineTotal = Quantity * UnitPrice)
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 3, UnitPrice = 149000m, LineTotal = 447000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 3, Quantity = 2, UnitPrice = 199000m, LineTotal = 398000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 7, Quantity = 1, UnitPrice = 3990000m, LineTotal = 3990000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 3, ProductId = 9, Quantity = 4, UnitPrice = 169000m, LineTotal = 676000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 30, Quantity = 1, UnitPrice = 79000m, LineTotal = 79000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 4, ProductId = 5, Quantity = 1, UnitPrice = 499000m, LineTotal = 499000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 29, Quantity = 1, UnitPrice = 39000m, LineTotal = 39000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 5, ProductId = 19, Quantity = 1, UnitPrice = 6990000m, LineTotal = 6990000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 11, Quantity = 1, UnitPrice = 790000m, LineTotal = 790000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 16, Quantity = 1, UnitPrice = 229000m, LineTotal = 229000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 6, ProductId = 12, Quantity = 1, UnitPrice = 259000m, LineTotal = 259000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 7, ProductId = 13, Quantity = 1, UnitPrice = 1290000m, LineTotal = 1290000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 7, ProductId = 1, Quantity = 2, UnitPrice = 149000m, LineTotal = 298000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 8, ProductId = 23, Quantity = 1, UnitPrice = 2990000m, LineTotal = 2990000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 9, ProductId = 10, Quantity = 2, UnitPrice = 189000m, LineTotal = 378000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 9, ProductId = 9, Quantity = 2, UnitPrice = 169000m, LineTotal = 338000m },
                new OrderDetail { OrderDetailId = 17, OrderId = 10, ProductId = 26, Quantity = 1, UnitPrice = 890000m, LineTotal = 890000m },
                new OrderDetail { OrderDetailId = 18, OrderId = 10, ProductId = 27, Quantity = 1, UnitPrice = 990000m, LineTotal = 990000m },
                new OrderDetail { OrderDetailId = 19, OrderId = 11, ProductId = 2, Quantity = 1, UnitPrice = 289000m, LineTotal = 289000m },
                new OrderDetail { OrderDetailId = 20, OrderId = 11, ProductId = 4, Quantity = 1, UnitPrice = 329000m, LineTotal = 329000m },
                new OrderDetail { OrderDetailId = 21, OrderId = 12, ProductId = 14, Quantity = 1, UnitPrice = 2490000m, LineTotal = 2490000m },
                new OrderDetail { OrderDetailId = 22, OrderId = 12, ProductId = 21, Quantity = 1, UnitPrice = 1190000m, LineTotal = 1190000m },
                new OrderDetail { OrderDetailId = 23, OrderId = 13, ProductId = 25, Quantity = 1, UnitPrice = 1990000m, LineTotal = 1990000m },
                new OrderDetail { OrderDetailId = 24, OrderId = 13, ProductId = 15, Quantity = 1, UnitPrice = 1890000m, LineTotal = 1890000m },
                new OrderDetail { OrderDetailId = 25, OrderId = 14, ProductId = 6, Quantity = 1, UnitPrice = 899000m, LineTotal = 899000m },
                new OrderDetail { OrderDetailId = 26, OrderId = 14, ProductId = 30, Quantity = 1, UnitPrice = 79000m, LineTotal = 79000m },
                new OrderDetail { OrderDetailId = 27, OrderId = 15, ProductId = 8, Quantity = 1, UnitPrice = 2890000m, LineTotal = 2890000m },
                new OrderDetail { OrderDetailId = 28, OrderId = 15, ProductId = 24, Quantity = 1, UnitPrice = 1190000m, LineTotal = 1190000m },
                new OrderDetail { OrderDetailId = 29, OrderId = 16, ProductId = 17, Quantity = 1, UnitPrice = 1590000m, LineTotal = 1590000m },
                new OrderDetail { OrderDetailId = 30, OrderId = 16, ProductId = 18, Quantity = 1, UnitPrice = 2190000m, LineTotal = 2190000m },
                new OrderDetail { OrderDetailId = 31, OrderId = 17, ProductId = 20, Quantity = 1, UnitPrice = 3490000m, LineTotal = 3490000m },
                new OrderDetail { OrderDetailId = 32, OrderId = 17, ProductId = 22, Quantity = 1, UnitPrice = 2690000m, LineTotal = 2690000m },
                new OrderDetail { OrderDetailId = 33, OrderId = 18, ProductId = 28, Quantity = 2, UnitPrice = 1890000m, LineTotal = 3780000m },
                new OrderDetail { OrderDetailId = 34, OrderId = 18, ProductId = 3, Quantity = 3, UnitPrice = 199000m, LineTotal = 597000m }
            );
        }
    }
}
