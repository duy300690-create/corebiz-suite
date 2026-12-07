using CoreBiz.Shared.Contracts.Localization;

namespace CoreBiz.Erp.Web.Helpers;

/// <summary>
/// Dịch vụ đa ngôn ngữ của cổng ERP (kế thừa lõi JsonLocalizerBase dùng chung).
/// </summary>
public class AppLocalizer(IWebHostEnvironment env) : JsonLocalizerBase(env.ContentRootPath, ValueKeyMap)
{
    private static readonly Dictionary<string, string> ValueKeyMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Nháp"] = "Status.Draft",
        ["Chờ duyệt"] = "Status.Pending",
        ["Đã duyệt"] = "Status.Approved",
        ["Hoàn tất"] = "Status.Completed",
        ["Hoàn thành"] = "Status.Completed",
        ["Đang làm việc"] = "Status.Working",
        ["Tạm nghỉ"] = "Status.OnLeave",
        ["Đã nghỉ việc"] = "Status.Resigned",
        ["Chờ xác nhận"] = "Status.PendingConfirm",
        ["Đang lập kế hoạch"] = "Status.Planning",
        ["Đang sản xuất"] = "Status.InProduction",
        ["Đang giao hàng"] = "Status.Shipping",
        ["Đã nhập kho"] = "Status.StockedIn",
        ["Chưa thanh toán"] = "Status.Unpaid",
        ["Đặt cọc 50%"] = "Status.Deposit50",
        ["Đã thanh toán"] = "Status.Paid",
        ["Chưa xuất"] = "Status.NotIssued",
        ["Đã xuất hóa đơn"] = "Status.Issued",
        ["Đã chi trả"] = "Status.PaidOut",
        ["Hết hàng"] = "Status.OutOfStock",
        ["Sắp hết hàng"] = "Status.LowStock",
        ["An toàn"] = "Status.Safe",
        ["Bình thường"] = "Priority.Normal",
        ["Cao"] = "Priority.High",
        ["Khẩn cấp"] = "Priority.Urgent",
        ["Nhập kho"] = "Type.StockIn",
        ["Xuất kho"] = "Type.StockOut",
        ["Phiếu thu"] = "Type.Receipt",
        ["Phiếu chi"] = "Type.Payment",
        ["Bút toán tổng hợp"] = "Type.Journal",
        ["Hồ sơ Bán hàng"] = "Type.SalesDossier",
        ["Hồ sơ Mua hàng"] = "Type.PurchaseDossier",
        ["Chuyển khoản"] = "Pay.BankTransfer",
        ["Tiền mặt"] = "Pay.Cash",
        ["Bán từ kho"] = "Feed.Type.WarehouseSale",
        ["Giao thẳng 3 bên"] = "Feed.Type.DropShip",
        ["Đổi cỡ viên / Trả hàng"] = "Feed.Type.ReturnSwap",
        ["Chờ duyệt vượt hạn mức"] = "Feed.Status.PendingCredit",
        ["Từ chối"] = "Feed.Status.Rejected",
        ["Tài xế đang giữ"] = "Feed.Cod.DriverHolding",
        ["Thủ quỹ đã xác nhận"] = "Feed.Cod.Confirmed",
        ["Trong hạn"] = "Feed.Aging.OnTime",
        ["Quá hạn 1–15 ngày"] = "Feed.Aging.D1_15",
        ["Quá hạn 16–30 ngày"] = "Feed.Aging.D16_30",
        ["Quá hạn 31–60 ngày"] = "Feed.Aging.D31_60",
        ["Quá hạn >60 ngày"] = "Feed.Aging.Over60",
        ["Xanh (>30 ngày)"] = "Feed.Date.Green",
        ["Vàng (15–30 ngày)"] = "Feed.Date.Yellow",
        ["Đỏ (<15 ngày)"] = "Feed.Date.Red",
        ["Đại lý"] = "Feed.Group.Dealer",
        ["Trại nuôi"] = "Feed.Group.Farm",
        ["Hộ lẻ"] = "Feed.Group.Retail",
        ["KHO-CHINH"] = "Feed.Wh.Main",
        ["KHO-LOI"] = "Feed.Wh.Damaged",
        ["KHO-THANG"] = "Feed.Wh.DropShip"
    };

    public string Status(string? rawValue) => MapValue(rawValue);
}
