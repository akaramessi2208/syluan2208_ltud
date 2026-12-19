using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    ConnectionProtocol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    WarrantyMonths = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Đèn thông minh", "Bóng đèn LED, dải đèn RGB, đèn ngủ điều khiển qua app" },
                    { 2, "Ổ cắm & Công tắc thông minh", "Ổ cắm hẹn giờ, công tắc cảm ứng, đo điện năng" },
                    { 3, "Camera an ninh", "Camera trong nhà, ngoài trời, quay 360 độ" },
                    { 4, "Khóa cửa thông minh", "Khóa vân tay, mã số, thẻ từ, mở bằng điện thoại" },
                    { 5, "Cảm biến thông minh", "Cảm biến cửa, chuyển động, khói, rò rỉ nước, nhiệt ẩm" },
                    { 6, "Trung tâm điều khiển (Hub)", "Gateway Zigbee, Matter, điều khiển hồng ngoại" },
                    { 7, "Loa & Trợ lý ảo", "Loa thông minh, màn hình thông minh điều khiển giọng nói" },
                    { 8, "Điều hòa & Quạt thông minh", "Remote IR thông minh, quạt đứng, quạt trần điều khiển app" },
                    { 9, "Rèm cửa tự động", "Động cơ rèm, rèm cuốn thông minh" },
                    { 10, "Robot hút bụi & Lau nhà", "Robot định vị lidar, lau nhà tự động" },
                    { 11, "Chuông cửa có hình", "Chuông cửa camera, màn hình trong nhà" },
                    { 12, "Máy lọc không khí", "Máy lọc không khí có cảm biến bụi mịn PM2.5" },
                    { 13, "Thiết bị bếp thông minh", "Nồi chiên không dầu, nồi cơm, ấm đun kết nối Wi-Fi" },
                    { 14, "Thiết bị mạng Wi-Fi & Mesh", "Router Wi-Fi 6, bộ phát mesh, bộ mở rộng sóng" },
                    { 15, "Phụ kiện & Pin", "Pin cảm biến, cáp, đế gắn, adapter nguồn" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, null, "Khách lẻ (không tích điểm)", "Chuẩn", "0000000000", 0 },
                    { 2, "12 Lê Lợi, Q.1, TP.HCM", "Nguyễn Văn An", "Bạc", "0901234501", 704 },
                    { 3, "45 Nguyễn Huệ, Q.1, TP.HCM", "Trần Thị Bình", "Bạch Kim", "0901234502", 2367 },
                    { 4, "88 Cách Mạng Tháng 8, Q.3, TP.HCM", "Lê Hoàng Cường", "Chuẩn", "0901234503", 263 },
                    { 5, "23 Điện Biên Phủ, Bình Thạnh, TP.HCM", "Phạm Minh Dũng", "Bạch Kim", "0901234504", 3665 },
                    { 6, "101 Phan Xích Long, Phú Nhuận, TP.HCM", "Hoàng Thu Hà", "Chuẩn", "0901234505", 128 },
                    { 7, "67 Võ Văn Tần, Q.3, TP.HCM", "Vũ Đức Huy", "Bạc", "0901234506", 698 },
                    { 8, "15 Nguyễn Trãi, Q.5, TP.HCM", "Đỗ Ngọc Lan", "Vàng", "0901234507", 1399 },
                    { 9, "9 Hoàng Văn Thụ, Tân Bình, TP.HCM", "Ngô Quốc Khánh", "Chuẩn", "0901234508", 401 },
                    { 10, "34 Lý Thường Kiệt, Q.10, TP.HCM", "Bùi Thanh Mai", "Bạc", "0901234509", 908 },
                    { 11, "56 Quang Trung, Gò Vấp, TP.HCM", "Dương Anh Tuấn", "Chuẩn", "0901234510", 211 },
                    { 12, "78 Nguyễn Văn Linh, Q.7, TP.HCM", "Lý Gia Bảo", "Bạch Kim", "0901234511", 2468 },
                    { 13, "20 Phạm Văn Đồng, Thủ Đức, TP.HCM", "Đặng Phương Thảo", "Bạc", "0901234512", 507 },
                    { 14, "5 Lũy Bán Bích, Tân Phú, TP.HCM", "Trương Hải Đăng", "Vàng", "0901234513", 1368 },
                    { 15, "41 Trường Chinh, Q.12, TP.HCM", "Mai Kim Ngân", "Chuẩn", "0901234514", 438 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "123456", "Admin", "admin01" },
                    { 2, "Trần Giám Đốc", true, "123456", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", true, "123456", "Cashier", "cashier01" },
                    { 4, "Phạm Bán Hàng", true, "123456", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", true, "123456", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", true, "123456", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", true, "123456", "Cashier", "cashier05" },
                    { 8, "Ngô Quản Kho", true, "123456", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", true, "123456", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", true, "123456", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", true, "123456", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", true, "123456", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", true, "123456", "Cashier", "cashier06" },
                    { 14, "Trương Vận Chuyển", true, "123456", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", true, "123456", "Admin", "supervisor" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier01", new DateTime(2026, 12, 1, 10, 13, 0, 0, DateTimeKind.Unspecified), 2, 845000m, "HD20261201-001", 84, 5 },
                    { 2, "cashier02", new DateTime(2026, 12, 1, 11, 26, 0, 0, DateTimeKind.Unspecified), 3, 3990000m, "HD20261201-002", 399, 1 },
                    { 3, "cashier03", new DateTime(2026, 12, 2, 12, 39, 0, 0, DateTimeKind.Unspecified), 1, 755000m, "HD20261202-003", 0, 5 },
                    { 4, "cashier04", new DateTime(2026, 12, 2, 13, 52, 0, 0, DateTimeKind.Unspecified), 4, 538000m, "HD20261202-004", 53, 2 },
                    { 5, "cashier05", new DateTime(2026, 12, 3, 14, 5, 0, 0, DateTimeKind.Unspecified), 5, 7780000m, "HD20261203-005", 778, 2 },
                    { 6, "cashier06", new DateTime(2026, 12, 3, 15, 18, 0, 0, DateTimeKind.Unspecified), 6, 488000m, "HD20261203-006", 48, 2 },
                    { 7, "cashier01", new DateTime(2026, 12, 4, 16, 31, 0, 0, DateTimeKind.Unspecified), 7, 1588000m, "HD20261204-007", 158, 3 },
                    { 8, "cashier02", new DateTime(2026, 12, 4, 17, 44, 0, 0, DateTimeKind.Unspecified), 8, 2990000m, "HD20261204-008", 299, 1 },
                    { 9, "cashier03", new DateTime(2026, 12, 5, 9, 57, 0, 0, DateTimeKind.Unspecified), 9, 716000m, "HD20261205-009", 71, 4 },
                    { 10, "cashier04", new DateTime(2026, 12, 5, 10, 10, 0, 0, DateTimeKind.Unspecified), 10, 1880000m, "HD20261205-010", 188, 2 },
                    { 11, "cashier05", new DateTime(2026, 12, 6, 11, 23, 0, 0, DateTimeKind.Unspecified), 11, 618000m, "HD20261206-011", 61, 2 },
                    { 12, "cashier06", new DateTime(2026, 12, 6, 12, 36, 0, 0, DateTimeKind.Unspecified), 12, 3680000m, "HD20261206-012", 368, 2 },
                    { 13, "cashier01", new DateTime(2026, 12, 7, 13, 49, 0, 0, DateTimeKind.Unspecified), 1, 3880000m, "HD20261207-013", 0, 2 },
                    { 14, "cashier02", new DateTime(2026, 12, 7, 14, 2, 0, 0, DateTimeKind.Unspecified), 13, 978000m, "HD20261207-014", 97, 2 },
                    { 15, "cashier03", new DateTime(2026, 12, 8, 15, 15, 0, 0, DateTimeKind.Unspecified), 14, 4080000m, "HD20261208-015", 408, 2 },
                    { 16, "cashier04", new DateTime(2026, 12, 8, 16, 28, 0, 0, DateTimeKind.Unspecified), 15, 3780000m, "HD20261208-016", 378, 2 },
                    { 17, "cashier05", new DateTime(2026, 12, 9, 17, 41, 0, 0, DateTimeKind.Unspecified), 3, 6180000m, "HD20261209-017", 618, 2 },
                    { 18, "cashier06", new DateTime(2026, 12, 9, 9, 54, 0, 0, DateTimeKind.Unspecified), 5, 4377000m, "HD20261209-018", 437, 5 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "ConnectionProtocol", "Price", "ProductName", "StockQuantity", "WarrantyMonths" },
                values: new object[,]
                {
                    { 1, "8930600000137", 1, "Wi-Fi", 149000m, "Bóng đèn LED Wi-Fi RGB 9W", 120, 12 },
                    { 2, "8930600000274", 1, "Wi-Fi", 289000m, "Dải đèn LED RGB thông minh 5m", 80, 12 },
                    { 3, "8930600000411", 2, "Wi-Fi", 199000m, "Ổ cắm thông minh Wi-Fi 16A có đo điện năng", 150, 12 },
                    { 4, "8930600000548", 2, "Zigbee", 329000m, "Công tắc cảm ứng thông minh 2 nút", 90, 24 },
                    { 5, "8930600000685", 3, "Wi-Fi", 499000m, "Camera Wi-Fi trong nhà 2K xoay 360", 70, 12 },
                    { 6, "8930600000822", 3, "Wi-Fi", 899000m, "Camera ngoài trời chống nước IP66 có đèn", 45, 18 },
                    { 7, "8930600000959", 4, "Bluetooth", 3990000m, "Khóa cửa vân tay thông minh 5 trong 1", 25, 24 },
                    { 8, "8930600001096", 4, "Bluetooth", 2890000m, "Khóa cửa mã số & thẻ từ cho căn hộ", 30, 24 },
                    { 9, "8930600001233", 5, "Zigbee", 169000m, "Cảm biến cửa từ không dây", 200, 12 },
                    { 10, "8930600001370", 5, "Zigbee", 189000m, "Cảm biến chuyển động PIR", 160, 12 },
                    { 11, "8930600001507", 6, "Zigbee", 790000m, "Hub trung tâm đa giao thức Zigbee/Matter", 55, 24 },
                    { 12, "8930600001644", 6, "Wi-Fi", 259000m, "Bộ điều khiển hồng ngoại vạn năng Wi-Fi", 110, 12 },
                    { 13, "8930600001781", 7, "Wi-Fi", 1290000m, "Loa thông minh trợ lý giọng nói tiếng Việt", 40, 12 },
                    { 14, "8930600001918", 7, "Wi-Fi", 2490000m, "Màn hình thông minh 8 inch điều khiển nhà", 20, 12 },
                    { 15, "8930600002055", 8, "Wi-Fi", 1890000m, "Quạt đứng thông minh điều khiển app", 35, 24 },
                    { 16, "8930600002192", 8, "Wi-Fi", 229000m, "Remote điều hòa thông minh IR", 130, 12 },
                    { 17, "8930600002329", 9, "Zigbee", 1590000m, "Động cơ rèm tự động cho ray rèm có sẵn", 38, 24 },
                    { 18, "8930600002466", 9, "Wi-Fi", 2190000m, "Rèm cuốn thông minh chống nắng", 22, 24 },
                    { 19, "8930600002603", 10, "Wi-Fi", 6990000m, "Robot hút bụi lidar kèm lau nhà", 18, 24 },
                    { 20, "8930600002740", 10, "Wi-Fi", 3490000m, "Robot hút bụi cơ bản định vị gyro", 28, 24 },
                    { 21, "8930600002877", 11, "Wi-Fi", 1190000m, "Chuông cửa camera pin sạc", 42, 12 },
                    { 22, "8930600003014", 11, "Wi-Fi", 2690000m, "Bộ chuông cửa màn hình trong nhà 7 inch", 16, 24 },
                    { 23, "8930600003151", 12, "Wi-Fi", 2990000m, "Máy lọc không khí phòng 30m2", 26, 24 },
                    { 24, "8930600003288", 12, "Bluetooth", 1190000m, "Máy lọc không khí mini để bàn", 48, 12 },
                    { 25, "8930600003425", 13, "Wi-Fi", 1990000m, "Nồi chiên không dầu 5L kết nối app", 33, 24 },
                    { 26, "8930600003562", 13, "Wi-Fi", 890000m, "Ấm đun nước thông minh giữ nhiệt", 50, 12 },
                    { 27, "8930600003699", 14, "Wi-Fi", 990000m, "Router Wi-Fi 6 AX1800", 60, 36 },
                    { 28, "8930600003836", 14, "Wi-Fi", 1890000m, "Bộ phát Wi-Fi Mesh 2 trạm", 32, 36 },
                    { 29, "8930600003973", 15, null, 39000m, "Pin CR2450 cho cảm biến (vỉ 2 viên)", 400, 6 },
                    { 30, "8930600004110", 15, null, 79000m, "Đế gắn tường & chân đế camera", 180, 6 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 447000m, 1, 1, 3, 149000m },
                    { 2, 398000m, 1, 3, 2, 199000m },
                    { 3, 3990000m, 2, 7, 1, 3990000m },
                    { 4, 676000m, 3, 9, 4, 169000m },
                    { 5, 79000m, 3, 30, 1, 79000m },
                    { 6, 499000m, 4, 5, 1, 499000m },
                    { 7, 39000m, 4, 29, 1, 39000m },
                    { 8, 6990000m, 5, 19, 1, 6990000m },
                    { 9, 790000m, 5, 11, 1, 790000m },
                    { 10, 229000m, 6, 16, 1, 229000m },
                    { 11, 259000m, 6, 12, 1, 259000m },
                    { 12, 1290000m, 7, 13, 1, 1290000m },
                    { 13, 298000m, 7, 1, 2, 149000m },
                    { 14, 2990000m, 8, 23, 1, 2990000m },
                    { 15, 378000m, 9, 10, 2, 189000m },
                    { 16, 338000m, 9, 9, 2, 169000m },
                    { 17, 890000m, 10, 26, 1, 890000m },
                    { 18, 990000m, 10, 27, 1, 990000m },
                    { 19, 289000m, 11, 2, 1, 289000m },
                    { 20, 329000m, 11, 4, 1, 329000m },
                    { 21, 2490000m, 12, 14, 1, 2490000m },
                    { 22, 1190000m, 12, 21, 1, 1190000m },
                    { 23, 1990000m, 13, 25, 1, 1990000m },
                    { 24, 1890000m, 13, 15, 1, 1890000m },
                    { 25, 899000m, 14, 6, 1, 899000m },
                    { 26, 79000m, 14, 30, 1, 79000m },
                    { 27, 2890000m, 15, 8, 1, 2890000m },
                    { 28, 1190000m, 15, 24, 1, 1190000m },
                    { 29, 1590000m, 16, 17, 1, 1590000m },
                    { 30, 2190000m, 16, 18, 1, 2190000m },
                    { 31, 3490000m, 17, 20, 1, 3490000m },
                    { 32, 2690000m, 17, 22, 1, 2690000m },
                    { 33, 3780000m, 18, 28, 2, 1890000m },
                    { 34, 597000m, 18, 3, 3, 199000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
