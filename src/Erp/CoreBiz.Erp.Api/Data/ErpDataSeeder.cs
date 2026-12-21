using CoreBiz.Erp.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreBiz.Erp.Api.Data;

public interface IErpDataSeeder
{
    Task ResetAndSeedAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Xóa sạch dữ liệu 16 bảng tiếng Việt trên PostgreSQL và nạp lại toàn bộ dữ liệu mẫu từ code trong 1 Transaction duy nhất.
/// Mỗi bản ghi tự động sinh khóa chính Key mới (Guid.NewGuid().ToString("N")) không trùng lặp.
/// </summary>
public class ErpDataSeeder(
    ErpDbContext db,
    ILogger<ErpDataSeeder> logger) : IErpDataSeeder
{
    public async Task ResetAndSeedAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var now = DateTimeOffset.UtcNow;

        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // 1. Clean toàn bộ dữ liệu 16 bảng tiếng Việt (con trước, cha sau)
            await db.ChiTietDonBanHang.ExecuteDeleteAsync(cancellationToken);
            await db.PhieuThuHoCod.ExecuteDeleteAsync(cancellationToken);
            await db.DonBanHang.ExecuteDeleteAsync(cancellationToken);
            await db.ChuyenXeGiaoHang.ExecuteDeleteAsync(cancellationToken);
            await db.LoTonKho.ExecuteDeleteAsync(cancellationToken);
            await db.ChiTietPhieuNhapKho.ExecuteDeleteAsync(cancellationToken);
            await db.PhieuNhapKho.ExecuteDeleteAsync(cancellationToken);
            await db.HoaDonMuaBan.ExecuteDeleteAsync(cancellationToken);
            await db.SanPhamThucAn.ExecuteDeleteAsync(cancellationToken);
            await db.KhachHangPhanPhoi.ExecuteDeleteAsync(cancellationToken);
            await db.CongTyVanTai.ExecuteDeleteAsync(cancellationToken);
            await db.NhaCungCap.ExecuteDeleteAsync(cancellationToken);
            await db.LoaiSanPham.ExecuteDeleteAsync(cancellationToken);
            await db.DonViTinh.ExecuteDeleteAsync(cancellationToken);
            await db.KhoaKyKeToan.ExecuteDeleteAsync(cancellationToken);
            await db.NhatKyHeThong.ExecuteDeleteAsync(cancellationToken);

            // 2. Nạp lại dữ liệu mẫu từ code (tự sinh Key Guid("N") mới cho từng bản ghi)
            db.DonViTinh.AddRange(
            [
                new() { MaDvt = "KG", TenDvt = "Kilôgam (Kg)", MaDvtCoSo = "KG", HeSoQuyDoi = 1m, DienGiai = "Đơn vị cơ sở chuẩn dùng tính tồn kho & giá vốn", LaDvtCoSo = true },
                new() { MaDvt = "BAO25", TenDvt = "Bao 25 Kg", MaDvtCoSo = "KG", HeSoQuyDoi = 25m, DienGiai = "Quy cách bao thức ăn thủy sản tiêu chuẩn" },
                new() { MaDvt = "BAO20", TenDvt = "Bao 20 Kg", MaDvtCoSo = "KG", HeSoQuyDoi = 20m, DienGiai = "Quy cách bao thức ăn cá biển / khoáng" },
                new() { MaDvt = "XO10", TenDvt = "Xô 10 Kg", MaDvtCoSo = "KG", HeSoQuyDoi = 10m, DienGiai = "Quy cách xô men vi sinh / chế phẩm sinh học" },
                new() { MaDvt = "TAN", TenDvt = "Tấn (1.000 Kg)", MaDvtCoSo = "KG", HeSoQuyDoi = 1000m, DienGiai = "Đơn vị mua sỉ đầu vào từ nhà máy" },
                new() { MaDvt = "PALLET40", TenDvt = "Pallet (40 Bao 25kg)", MaDvtCoSo = "KG", HeSoQuyDoi = 1000m, DienGiai = "Đơn vị xếp kho & bốc xếp xe tải" }
            ]);

            db.LoaiSanPham.AddRange(
            [
                new() { MaLoai = "TA-TOM", TenLoai = "Thức ăn Tôm (Thẻ / Sú)", DvtMacDinh = "KG", MoTa = "Thức ăn mảnh số 0, viên nổi/chìm độ đạm 38% – 43%" },
                new() { MaLoai = "TA-CA", TenLoai = "Thức ăn Cá (Tra / Rô phi / Cá biển)", DvtMacDinh = "KG", MoTa = "Thức ăn viên nổi 28% – 42% đạm cho cá nước ngọt & biển" },
                new() { MaLoai = "KHOANG-VS", TenLoai = "Khoáng tạt & Men vi sinh", DvtMacDinh = "KG", MoTa = "Chế phẩm xử lý đáy ao, tăng kiềm, khoáng đa vi lượng" },
                new() { MaLoai = "PHU-GIA", TenLoai = "Dinh dưỡng bổ sung & Vitamin", DvtMacDinh = "KG", MoTa = "Acid amin, men tiêu hóa, vitamin C trộn thức ăn" },
                new() { MaLoai = "VAT-TU", TenLoai = "Vật tư & Dụng cụ ao nuôi", DvtMacDinh = "KG", MoTa = "Nhá/vó kiểm tra thức ăn, bộ test nước, bạt lót" }
            ]);

            db.NhaCungCap.AddRange(
            [
                new() { MaNcc = "NCC-CP", TenCongTy = "Công ty CP Chăn Nuôi C.P. Việt Nam", MaSoThue = "3600224423", SoDienThoai = "0251-3836251", NguoiLienHe = "Anh Hoàng Minh (P. Kinh Doanh)", DiaChi = "KCN Biên Hòa II, Đồng Nai", SoHopDong = "HD-NCC-2026/CP-01", NgayHetHanHopDong = new DateOnly(2026, 12, 31), NoPhaiTra = 185_000_000m, GhiChu = "Chiết khấu sản lượng cuối quý 3%" },
                new() { MaNcc = "NCC-GRO", TenCongTy = "Công ty TNHH Grobest Industrial Việt Nam", MaSoThue = "3600483910", SoDienThoai = "0251-3936888", NguoiLienHe = "Chị Thanh Thảo", DiaChi = "KCN Amata, TP. Biên Hòa, Đồng Nai", SoHopDong = "HD-NCC-2026/GRO-04", NgayHetHanHopDong = new DateOnly(2026, 12, 31), NoPhaiTra = 92_400_000m, GhiChu = "Giao thẳng từ nhà máy Đồng Nai" },
                new() { MaNcc = "NCC-CAR", TenCongTy = "Công ty TNHH Cargill Việt Nam", MaSoThue = "3600233172", SoDienThoai = "028-54161500", NguoiLienHe = "Anh Quốc Bảo", DiaChi = "KCN Sóng Thần, Bình Dương", SoHopDong = "HD-NCC-2026/CAR-02", NgayHetHanHopDong = new DateOnly(2027, 3, 31), NoPhaiTra = 64_000_000m, GhiChu = "Chuyên cám cá tra & rô phi" },
                new() { MaNcc = "NCC-UNI", TenCongTy = "Công ty TNHH Uni-President Việt Nam", MaSoThue = "3700360198", SoDienThoai = "0274-3790811", NguoiLienHe = "Anh Minh Trí", DiaChi = "KCN Sóng Thần II, Bình Dương", SoHopDong = "HD-NCC-2026/UNI-09", NgayHetHanHopDong = new DateOnly(2026, 11, 30), NoPhaiTra = 0m, GhiChu = "Thanh toán ngay 100%" }
            ]);

            db.CongTyVanTai.AddRange(
            [
                new() { MaVanTai = "VT-MINHLONG", TenCongTy = "Chành Xe & Vận Tải Minh Long", MaSoThue = "1801542390", SoDienThoai = "0908-334-556", TenTaiXe = "Nguyễn Văn Hùng", BienSoXe = "65C-084.21 / 65C-112.09", TuyenChinh = "Đồng Nai / Bình Dương ↔ Cần Thơ - Sóc Trăng", SoHopDong = "HD-VT-2026/ML-01", CuocMacDinh = 3_200_000m, GhiChu = "Xe tải mui bạt 8 tấn – 15 tấn" },
                new() { MaVanTai = "VT-NAMBO", TenCongTy = "Công ty Vận Tải Thủy Bộ Nam Bộ", MaSoThue = "0312894511", SoDienThoai = "0913-778-902", TenTaiXe = "Trần Thanh Tùng", BienSoXe = "51D-449.18", TuyenChinh = "TP.HCM ↔ Bến Tre - Trà Vinh", SoHopDong = "HD-VT-2026/NB-03", CuocMacDinh = 2_500_000m, GhiChu = "Hỗ trợ bốc xếp tận ao" },
                new() { MaVanTai = "VT-CAMAU", TenCongTy = "Nhà Xe Phước Thành Cà Mau", MaSoThue = "2001298744", SoDienThoai = "0949-221-678", TenTaiXe = "Lê Hoàng Nam", BienSoXe = "69C-052.88", TuyenChinh = "Cần Thơ ↔ Bạc Liêu - Cà Mau", SoHopDong = "HD-VT-2026/PT-05", CuocMacDinh = 3_800_000m, GhiChu = "Chuyên tuyến vùng tôm Đầm Dơi" },
                new() { MaVanTai = "VT-NOIBO", TenCongTy = "Đội Xe Nội Bộ Công Ty", MaSoThue = "N/A", SoDienThoai = "0909-111-222", TenTaiXe = "Phạm Văn Lợi", BienSoXe = "65C-019.45", TuyenChinh = "Giao nội tỉnh Cần Thơ & Hậu Giang", SoHopDong = "NOI-BO", CuocMacDinh = 850_000m, GhiChu = "Tính chi phí nhiên liệu & phụ xe" }
            ]);

            db.SanPhamThucAn.AddRange(
            [
                new() { MaSanPham = "AQP-TOM-901-25", TenSanPham = "Cám Tôm Thẻ Số 1 Siêu Đạm 42%", MaLoai = "TA-TOM", ThuongHieu = "AquaPro", DoiTuongNuoi = "Tôm thẻ", DonViTinh = "Bao", MaDvtCoSo = "KG", TrongLuongKg = 25m, LaPhiCam = false, CoVien = "1.2mm", DoDamPhanTram = 42m, GiaVon = 540_000m, GiaBan = 615_000m, TonToiThieuBao = 80 },
                new() { MaSanPham = "AQP-TOM-902-25", TenSanPham = "Cám Tôm Thẻ Số 2 Tăng Trọng 40%", MaLoai = "TA-TOM", ThuongHieu = "AquaPro", DoiTuongNuoi = "Tôm thẻ", DonViTinh = "Bao", MaDvtCoSo = "KG", TrongLuongKg = 25m, LaPhiCam = false, CoVien = "1.8mm", DoDamPhanTram = 40m, GiaVon = 515_000m, GiaBan = 585_000m, TonToiThieuBao = 100 },
                new() { MaSanPham = "VNG-CA-305-25", TenSanPham = "Cám Cá Tra Nổi 30% Đạm", MaLoai = "TA-CA", ThuongHieu = "VinaGrow", DoiTuongNuoi = "Cá tra", DonViTinh = "Bao", MaDvtCoSo = "KG", TrongLuongKg = 25m, LaPhiCam = false, CoVien = "4.0mm", DoDamPhanTram = 30m, GiaVon = 295_000m, GiaBan = 340_000m, TonToiThieuBao = 120 },
                new() { MaSanPham = "BIO-HEO-102-40", TenSanPham = "Cám Heo Thịt Siêu Nạc Bao 40kg", MaLoai = "TA-CA", ThuongHieu = "BioFeed", DoiTuongNuoi = "Heo thịt", DonViTinh = "Bao", MaDvtCoSo = "KG", TrongLuongKg = 40m, LaPhiCam = false, CoVien = "3.5mm", DoDamPhanTram = 18m, GiaVon = 490_000m, GiaBan = 555_000m, TonToiThieuBao = 60 },
                new() { MaSanPham = "OCM-BIO-MEN-01", TenSanPham = "Men Vi Sinh Xử Lý Đáy Ao (Phi-cám)", MaLoai = "KHOANG-VS", ThuongHieu = "OceanMax", DoiTuongNuoi = "Thuốc/Vi sinh", DonViTinh = "Gói", MaDvtCoSo = "KG", TrongLuongKg = 1m, LaPhiCam = true, CoVien = "Bột hòa tan", DoDamPhanTram = 0m, GiaVon = 115_000m, GiaBan = 165_000m, TonToiThieuBao = 40 }
            ]);

            db.KhachHangPhanPhoi.AddRange(
            [
                new() { MaKhachHang = "DL-001", TenKhachHang = "Đại lý Thủy sản Minh Phát (Demo)", NhomKhachHang = "Đại lý", SoZalo = "0900 111 001", TuyenBanHang = "Tuyến Ven Biển Đông", NhanVienPhuTrach = "Nguyễn Minh Tùng", NhomGia = "Giá Đại lý C1", HanMucCongNo = 450_000_000m, CongNoHienTai = 385_000_000m, SoNgayNo = 30, SoNgayQuaHan = 0, DanhSachMaAo = [] },
                new() { MaKhachHang = "TR-002", TenKhachHang = "Trại Tôm Công Nghệ An Hòa (Demo)", NhomKhachHang = "Trại nuôi", SoZalo = "0900 111 002", TuyenBanHang = "Tuyến Kênh Xáng", NhanVienPhuTrach = "Trần Hoàng Nam", NhomGia = "Giá Trại Lớn", HanMucCongNo = 300_000_000m, CongNoHienTai = 328_000_000m, SoNgayNo = 45, SoNgayQuaHan = 18, DanhSachMaAo = ["VU1-AO1", "VU1-AO2", "VU1-AO3"] },
                new() { MaKhachHang = "TR-003", TenKhachHang = "Trại Cá Tra Hưng Thịnh (Demo)", NhomKhachHang = "Trại nuôi", SoZalo = "0900 111 003", TuyenBanHang = "Tuyến Sông Tiền", NhanVienPhuTrach = "Nguyễn Minh Tùng", NhomGia = "Giá Trại Lớn", HanMucCongNo = 500_000_000m, CongNoHienTai = 210_000_000m, SoNgayNo = 30, SoNgayQuaHan = 42, DanhSachMaAo = ["VU2-AO1", "VU2-AO2"] },
                new() { MaKhachHang = "HL-004", TenKhachHang = "Hộ nuôi Thanh Bình (Demo)", NhomKhachHang = "Hộ lẻ", SoZalo = "0900 111 004", TuyenBanHang = "Tuyến Ven Biển Đông", NhanVienPhuTrach = "Lê Thị Hạnh", NhomGia = "Giá Hộ lẻ", HanMucCongNo = 50_000_000m, CongNoHienTai = 18_500_000m, SoNgayNo = 15, SoNgayQuaHan = 0, DanhSachMaAo = ["AO-NHA"] }
            ]);

            db.LoTonKho.AddRange(
            [
                new() { MaLo = "LOT-AQP-2610A", MaKho = "KHO-CHINH", MaSanPham = "AQP-TOM-901-25", TenSanPham = "Cám Tôm Thẻ Số 1 Siêu Đạm 42%", TrongLuongKg = 25m, LaPhiCam = false, SoLuongBao = 140, NgaySanXuat = today.AddDays(-78), HanSuDung = today.AddDays(12) },
                new() { MaLo = "LOT-AQP-2611B", MaKho = "KHO-CHINH", MaSanPham = "AQP-TOM-902-25", TenSanPham = "Cám Tôm Thẻ Số 2 Tăng Trọng 40%", TrongLuongKg = 25m, LaPhiCam = false, SoLuongBao = 320, NgaySanXuat = today.AddDays(-65), HanSuDung = today.AddDays(25) },
                new() { MaLo = "LOT-VNG-2612A", MaKho = "KHO-CHINH", MaSanPham = "VNG-CA-305-25", TenSanPham = "Cám Cá Tra Nổi 30% Đạm", TrongLuongKg = 25m, LaPhiCam = false, SoLuongBao = 560, NgaySanXuat = today.AddDays(-18), HanSuDung = today.AddDays(102) },
                new() { MaLo = "LOT-BIO-2611C", MaKho = "KHO-CHINH", MaSanPham = "BIO-HEO-102-40", TenSanPham = "Cám Heo Thịt Siêu Nạc Bao 40kg", TrongLuongKg = 40m, LaPhiCam = false, SoLuongBao = 180, NgaySanXuat = today.AddDays(-25), HanSuDung = today.AddDays(65) },
                new() { MaLo = "LOT-OCM-2610M", MaKho = "KHO-CHINH", MaSanPham = "OCM-BIO-MEN-01", TenSanPham = "Men Vi Sinh Xử Lý Đáy Ao (Phi-cám)", TrongLuongKg = 1m, LaPhiCam = true, SoLuongBao = 120, NgaySanXuat = today.AddDays(-30), HanSuDung = today.AddDays(330) },
                new() { MaLo = "LOT-LOI-RACH01", MaKho = "KHO-LOI", MaSanPham = "AQP-TOM-902-25", TenSanPham = "Cám Tôm Thẻ Số 2 (Dồn bao rách thanh lý)", TrongLuongKg = 25m, LaPhiCam = false, SoLuongBao = 12, NgaySanXuat = today.AddDays(-50), HanSuDung = today.AddDays(40) }
            ]);

            db.DonBanHang.AddRange(
            [
                new() { MaDonHang = "DH-2026-101", LoaiDonHang = "Bán từ kho", NgayDatHang = today.AddDays(-2), MaKhachHang = "DL-001", TenKhachHang = "Đại lý Thủy sản Minh Phát (Demo)", MaKho = "KHO-CHINH", BienSoXe = "65C-001.23", PhiVanChuyen = 1_500_000m, TrangThai = "Hoàn tất", GhiChu = "Mua 100 bao tặng 2 bao khuyến mãi vụ mới" },
                new() { MaDonHang = "GT-2026-205", LoaiDonHang = "Giao thẳng 3 bên", NgayDatHang = today.AddDays(-1), MaKhachHang = "TR-003", TenKhachHang = "Trại Cá Tra Hưng Thịnh (Demo)", MaAoNuoi = "VU2-AO1", TenNhaMay = "Nhà máy VinaGrow (Demo)", MaKho = "KHO-THANG", BienSoXe = "66C-008.99", PhiVanChuyen = 0m, CoHoaDonNhaMay = true, TrangThai = "Đang giao", GhiChu = "Chuyến 15 tấn giao thẳng nhà máy về trại (tồn kho công ty = 0)" },
                new() { MaDonHang = "DH-2026-102", LoaiDonHang = "Bán từ kho", NgayDatHang = today, MaKhachHang = "TR-002", TenKhachHang = "Trại Tôm Công Nghệ An Hòa (Demo)", MaAoNuoi = "VU1-AO2", MaKho = "KHO-CHINH", BienSoXe = "65C-004.56", PhiVanChuyen = -600_000m, VuotHanMucCongNo = true, TrangThai = "Chờ duyệt vượt hạn mức", GhiChu = "Khách tự đánh xe lấy (trừ hỗ trợ 600k) • Nợ mới vượt trần 300tr" }
            ]);

            db.ChiTietDonBanHang.AddRange(
            [
                new() { MaDonHang = "DH-2026-101", MaSanPham = "AQP-TOM-901-25", TenSanPham = "Cám Tôm Thẻ Số 1 Siêu Đạm 42%", SoLuongBao = 100, TrongLuongKg = 25m, DonGia = 615_000m, ChietKhauTrucTiepMoiBao = 10_000m, LaHangTang = false },
                new() { MaDonHang = "DH-2026-101", MaSanPham = "AQP-TOM-901-25", TenSanPham = "Cám Tôm Thẻ Số 1 Siêu Đạm 42% (Hàng tặng)", SoLuongBao = 2, TrongLuongKg = 25m, DonGia = 0m, ChietKhauTrucTiepMoiBao = 0m, LaHangTang = true },
                new() { MaDonHang = "GT-2026-205", MaSanPham = "VNG-CA-305-25", TenSanPham = "Cám Cá Tra Nổi 30% Đạm", SoLuongBao = 600, TrongLuongKg = 25m, DonGia = 340_000m, ChietKhauTrucTiepMoiBao = 8_000m, LaHangTang = false },
                new() { MaDonHang = "DH-2026-102", MaSanPham = "AQP-TOM-902-25", TenSanPham = "Cám Tôm Thẻ Số 2 Tăng Trọng 40%", SoLuongBao = 120, TrongLuongKg = 25m, DonGia = 585_000m, ChietKhauTrucTiepMoiBao = 5_000m, LaHangTang = false }
            ]);

            db.PhieuThuHoCod.AddRange(
            [
                new() { MaPhieuCod = "COD-2026-01", MaDonHang = "DH-2026-101", TenKhachHang = "Đại lý Thủy sản Minh Phát (Demo)", NguoiThuTien = "Tài xế Phạm Văn Hùng", SoTien = 45_000_000m, ThoiGianThu = now.AddHours(-5), TrangThai = "Tài xế đang giữ" },
                new() { MaPhieuCod = "COD-2026-02", MaDonHang = "DH-2026-098", TenKhachHang = "Hộ nuôi Thanh Bình (Demo)", NguoiThuTien = "Sale Lê Thị Hạnh", SoTien = 18_500_000m, ThoiGianThu = now.AddDays(-1), TrangThai = "Thủ quỹ đã xác nhận" }
            ]);

            db.ChuyenXeGiaoHang.AddRange(
            [
                new() { MaChuyenXe = "XE-2026-01", NgayGiaoHang = today, LoaiPhuongTien = "Xe tải 8 tấn", BienSoXe = "65C-001.23", TenTaiXe = "Phạm Văn Hùng", TuyenDuong = "Tuyến Ven Biển Đông", TaiTrongToiDaTan = 8.0m, TaiTrongDaXepTan = 7.5m, DanhSachMaDonHang = "DH-2026-101, DH-2026-104", ChiPhiVanTai = 2_400_000m, DonGiaBocXepMoiTan = 35_000m, DaXacNhanEpod = true, TrangThai = "Hoàn tất" },
                new() { MaChuyenXe = "GHE-2026-02", NgayGiaoHang = today, LoaiPhuongTien = "Ghe sà lan 25 tấn", BienSoXe = "SG-0099-DEMO", TenTaiXe = "Nguyễn Văn Tám", TuyenDuong = "Tuyến Sông Tiền", TaiTrongToiDaTan = 25.0m, TaiTrongDaXepTan = 21.5m, DanhSachMaDonHang = "GT-2026-205, DH-2026-105", ChiPhiVanTai = 5_200_000m, DonGiaBocXepMoiTan = 35_000m, DaXacNhanEpod = false, TrangThai = "Đang giao" }
            ]);

            db.PhieuNhapKho.AddRange(
            [
                new() { MaPhieuNhap = "PNK-2026-001", NgayNhap = today.AddDays(-5), MaNcc = "NCC-CP", TenNcc = "Công ty CP Chăn Nuôi C.P. Việt Nam", SoHopDong = "HD-NCC-2026/CP-01", MaVanTai = "VT-MINHLONG", TenVanTai = "Chành Xe & Vận Tải Minh Long (65C-084.21)", PhiVanTai = 3_200_000m, MaKho = "KHO-CHINH", SoHoaDon = "HDN-2026-001", TrangThaiKho = "Đã nhập kho", TrangThaiThanhToan = "Thanh toán một phần", GhiChu = "Nhập bổ sung cám tôm thẻ đầu vụ" },
                new() { MaPhieuNhap = "PNK-2026-002", NgayNhap = today.AddDays(-2), MaNcc = "NCC-CAR", TenNcc = "Công ty TNHH Cargill Việt Nam", SoHopDong = "HD-NCC-2026/CAR-02", MaVanTai = "VT-NAMBO", TenVanTai = "Công ty Vận Tải Thủy Bộ Nam Bộ (51D-449.18)", PhiVanTai = 2_500_000m, MaKho = "KHO-CHINH", SoHoaDon = "HDN-2026-002", TrangThaiKho = "Đã nhập kho", TrangThaiThanhToan = "Chưa thanh toán", GhiChu = "Nhập cám cá tra 28% đạm lô mới" }
            ]);

            db.ChiTietPhieuNhapKho.AddRange(
            [
                new() { MaPhieuNhap = "PNK-2026-001", MaSanPham = "CP-9002", TenSanPham = "Thức Ăn Tôm Thẻ CP Blanca Số 2", DvtGiaoDich = "BAO25", SoLuongGiaoDich = 200m, HeSoQuyDoi = 25m, DvtCoSo = "KG", DonGiaVnd = 580_000m },
                new() { MaPhieuNhap = "PNK-2026-001", MaSanPham = "CP-9001", TenSanPham = "Thức Ăn Tôm Thẻ CP Blanca Số 0", DvtGiaoDich = "BAO25", SoLuongGiaoDich = 80m, HeSoQuyDoi = 25m, DvtCoSo = "KG", DonGiaVnd = 625_000m },
                new() { MaPhieuNhap = "PNK-2026-002", MaSanPham = "CAR-TRA28", TenSanPham = "Thức Ăn Cá Tra Nổi Cargill 28%", DvtGiaoDich = "TAN", SoLuongGiaoDich = 10m, HeSoQuyDoi = 1000m, DvtCoSo = "KG", DonGiaVnd = 12_480_000m }
            ]);

            db.HoaDonMuaBan.AddRange(
            [
                new() { SoHoaDon = "HDN-2026-001", LoaiHoaDon = "Hóa đơn Nhập", NgayHoaDon = today.AddDays(-5), MaChungTuGoc = "PNK-2026-001", MaDoiTac = "NCC-CP", TenDoiTac = "Công ty CP Chăn Nuôi C.P. Việt Nam", SoHopDong = "HD-NCC-2026/CP-01", TenVanTai = "Vận Tải Minh Long", TienHang = 166_000_000m, PhiVanTai = 3_200_000m, DaThanhToan = 100_000_000m, GhiChu = "Đã chuyển khoản đợt 1" },
                new() { SoHoaDon = "HDN-2026-002", LoaiHoaDon = "Hóa đơn Nhập", NgayHoaDon = today.AddDays(-2), MaChungTuGoc = "PNK-2026-002", MaDoiTac = "NCC-CAR", TenDoiTac = "Công ty TNHH Cargill Việt Nam", SoHopDong = "HD-NCC-2026/CAR-02", TenVanTai = "Vận Tải Nam Bộ", TienHang = 124_800_000m, PhiVanTai = 2_500_000m, DaThanhToan = 0m, GhiChu = "Công nợ 30 ngày theo hợp đồng" },
                new() { SoHoaDon = "HDX-2026-001", LoaiHoaDon = "Hóa đơn Xuất", NgayHoaDon = today.AddDays(-3), MaChungTuGoc = "DH-2026-101", MaDoiTac = "DL-001", TenDoiTac = "Đại lý Thủy sản Minh Phát (Demo)", SoHopDong = "HD-KH-2026/MT-01", TenVanTai = "Đội Xe Nội Bộ", TienHang = 77_400_000m, PhiVanTai = 850_000m, DaThanhToan = 78_250_000m, GhiChu = "Đã thu đủ tiền chuyển khoản" },
                new() { SoHoaDon = "HDX-2026-002", LoaiHoaDon = "Hóa đơn Xuất", NgayHoaDon = today.AddDays(-1), MaChungTuGoc = "DH-2026-102", MaDoiTac = "TR-002", TenDoiTac = "Trại Tôm Công Nghệ An Hòa (Demo)", SoHopDong = "HD-KH-2026/HH-08", TenVanTai = "Nhà Xe Phước Thành", TienHang = 54_000_000m, PhiVanTai = 1_500_000m, DaThanhToan = 20_000_000m, GhiChu = "Khách hẹn tất toán cuối tuần" }
            ]);

            db.KhoaKyKeToan.Add(new KhoaKyKeToanEntity
            {
                DaKhoaSo = true,
                KhoaDenKy = "2026-11",
                NguoiCapNhat = "Giám đốc (Demo)",
                ThoiGianCapNhat = now.AddDays(-2)
            });

            db.NhatKyHeThong.Add(new NhatKyHeThongEntity
            {
                ThoiGian = now,
                NguoiThucHien = "Admin",
                PhanHe = "Hệ thống",
                HanhDong = "Làm lại dữ liệu mẫu",
                ChiTiet = "Đã làm sạch 16 bảng PostgreSQL và nạp lại toàn bộ dữ liệu mẫu ban đầu."
            });

            await db.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);

            logger.LogInformation("Đã làm sạch và khôi phục toàn bộ dữ liệu mẫu trên PostgreSQL thành công.");
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(cancellationToken);
            logger.LogError(ex, "Lỗi khi làm lại dữ liệu mẫu trên PostgreSQL — đã rollback toàn bộ transaction.");
            throw;
        }
    }
}
