# CoreBiz Suite

Giải pháp phần mềm doanh nghiệp (.NET 10) gồm 2 hệ thống tách biệt, viết bằng **ASP.NET Core Razor Pages** thuần kết hợp **jQuery**, dễ đọc HTML khi F12 và dễ bảo trì:

1. **CoreBiz ERP (Quản trị doanh nghiệp nội bộ):**
   - `CoreBiz.Erp.Web`: **ASP.NET Core Razor Pages** + **Bootstrap 5.3.9** + **jQuery 4.1.0** + **DataTables 3.1.6** + **SweetAlert2 11.26.26** + **Chart.js 4.6.2** (100% miễn phí MIT).
   - `CoreBiz.Erp.Api`: **Web API (`Controller → Interface → Service`)** hỗ trợ đầy đủ CRUD, Import CSV, tra cứu mã nhanh toàn công ty, dữ liệu giả lập trong RAM.
   - **Phân hệ đã dựng:**
     - Tổng quan & Biểu đồ doanh thu (`Index.cshtml`, Chart.js)
     - Quản lý sản phẩm (`Products.cshtml`) — Modal Popup Thêm/Sửa, SweetAlert2 xác nhận Xóa, DataTables Tìm mã/Sort/Phân trang, Import/Export CSV
     - Quản lý kho & Phiếu nhập/xuất (`Inventory.cshtml`) — CRUD Popup phiếu kho, Export tồn kho CSV
     - Đơn bán hàng (`SalesOrders.cshtml`) — CRUD Popup, chuyển nhanh sang xuất hóa đơn
     - Hồ sơ mua bán & Hợp đồng (`TradeDossiers.cshtml`) — Bảng kê nhiều dòng hàng hóa động bằng jQuery, tính VAT, In hồ sơ
     - Khách hàng CRM (`Customers.cshtml`) — CRUD Popup, Import/Export CSV
     - Quản lý sản xuất (`Production.cshtml`) — CRUD Popup, thanh tiến độ %, Export CSV
     - Mua hàng & Nhà cung cấp (`Purchasing.cshtml`) — CRUD Popup cho cả PO và NCC
     - Kế toán thu/chi (`Accounting.cshtml`) — Lọc theo khoảng ngày, In số liệu thu chi, Import/Export CSV
     - Hóa đơn theo ngày (`Invoices.cshtml`) — Xuất hóa đơn GTGT, lọc & in bảng kê hóa đơn theo ngày, Export CSV
     - Nhân sự (`Hr.cshtml`) — CRUD Popup, Import/Export CSV
     - Tiền lương (`Payroll.cshtml`) — CRUD Popup tự tính thực lĩnh realtime, In phiếu lương cá nhân, Export CSV
     - Phân quyền người dùng & Ma trận vai trò RBAC (`AccessControl.cshtml`)
     - Nhật ký thao tác hệ thống (`AuditLogs.cshtml`)
     - Tra cứu mã nhanh toàn hệ thống (`Ctrl+K` trên Topbar `_Layout.cshtml`)

2. **CoreBiz Public (Website quảng bá doanh nghiệp):**
   - `CoreBiz.Public.Web`: **ASP.NET Core Razor Pages + Bootstrap 5.3.9** (có tìm kiếm & lọc sản phẩm, form gửi tư vấn báo giá).
   - `CoreBiz.Public.Api`: **Web API (`Controller → Interface → Service`)** cung cấp hồ sơ công ty, sản phẩm nổi bật, tin tức và nhận yêu cầu tư vấn.

## Cách chạy thử (khi máy đã cài .NET 10 SDK)

- Chạy API ERP (`http://localhost:5101`):
  `dotnet run --project src/Erp/CoreBiz.Erp.Api`
- Chạy Web ERP (`http://localhost:5201`):
  `dotnet run --project src/Erp/CoreBiz.Erp.Web`
- Chạy API Quảng bá (`http://localhost:5102`):
  `dotnet run --project src/Public/CoreBiz.Public.Api`
- Chạy Web Quảng bá (`http://localhost:5202`):
  `dotnet run --project src/Public/CoreBiz.Public.Web`
