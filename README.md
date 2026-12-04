# CoreBiz Suite

Giải pháp phần mềm doanh nghiệp (.NET 10) gồm 2 hệ thống tách biệt:

1. **CoreBiz ERP (Quản trị doanh nghiệp nội bộ):**
   - `CoreBiz.Erp.Web`: **Blazor Interactive Server + MudBlazor 8.0** (100% component C#, không tự viết `<div>`/JS), gọi trực tiếp qua tầng `Services/` tới API.
   - `CoreBiz.Erp.Api`: **Web API (`Controller → Interface → Service`)** sử dụng dữ liệu giả lập trong RAM (chưa nối Database).
   - **Phân hệ đã dựng:**
     - Tổng quan & Biểu đồ doanh thu / cơ cấu (`Home.razor`, `DashboardController`)
     - Quản lý sản phẩm (`Products.razor`, `ProductsController`)
     - Quản lý kho & Phiếu nhập/xuất (`Inventory.razor`, `InventoryController`)
     - Đơn bán hàng (`SalesOrders.razor`, `SalesOrdersController`)
     - Khách hàng CRM (`Customers.razor`, `CustomersController`)
     - Quản lý sản xuất (`Production.razor`, `ProductionController`)
     - Mua hàng & Nhà cung cấp (`Purchasing.razor`, `PurchasingController`)
     - Kế toán thu/chi (`Accounting.razor`, `AccountingController`)
     - Nhân sự (`Hr.razor`, `HrController`)
     - Tiền lương (`Payroll.razor`, `PayrollController`)
     - Phân quyền người dùng & Ma trận vai trò RBAC (`AccessControl.razor`, `AccessControlController`)
     - Nhật ký thao tác hệ thống (`AuditLogs.razor`, `AuditLogsController`)

2. **CoreBiz Public (Website quảng bá doanh nghiệp):**
   - `CoreBiz.Public.Web`: **ASP.NET Core Razor Pages + Bootstrap 5 + AOS + Swiper.js** (chuẩn SEO, giao diện hiện đại, có form gửi tư vấn báo giá).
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
