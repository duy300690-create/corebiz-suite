using CoreBiz.Erp.Api.Interfaces;
using CoreBiz.Shared.Contracts.Erp;

namespace CoreBiz.Erp.Api.Services;

public class SmeTradeService(
    IFeedDistributionService dichVuKhoPhanPhoi,
    ILogger<SmeTradeService> logger) : ISmeTradeService
{
    private readonly object _khoaDongBo = new();

    private readonly List<DonViTinhDto> _dsDonViTinh = CreateInitialDonViTinh();
    private readonly List<LoaiSanPhamDto> _dsLoaiSanPham = CreateInitialLoaiSanPham();
    private readonly List<NhaCungCapDto> _dsNhaCungCap = CreateInitialNhaCungCap();
    private readonly List<CongTyVanTaiDto> _dsVanTai = CreateInitialVanTai();
    private readonly List<PhieuNhapKhoDto> _dsPhieuNhap = CreateInitialPhieuNhap();
    private readonly List<HoaDonMuaBanDto> _dsHoaDon = CreateInitialHoaDon();

    public void ResetData()
    {
        lock (_khoaDongBo)
        {
            _dsDonViTinh.Clear();
            _dsDonViTinh.AddRange(CreateInitialDonViTinh());

            _dsLoaiSanPham.Clear();
            _dsLoaiSanPham.AddRange(CreateInitialLoaiSanPham());

            _dsNhaCungCap.Clear();
            _dsNhaCungCap.AddRange(CreateInitialNhaCungCap());

            _dsVanTai.Clear();
            _dsVanTai.AddRange(CreateInitialVanTai());

            _dsPhieuNhap.Clear();
            _dsPhieuNhap.AddRange(CreateInitialPhieuNhap());

            _dsHoaDon.Clear();
            _dsHoaDon.AddRange(CreateInitialHoaDon());
        }
    }

    private static List<DonViTinhDto> CreateInitialDonViTinh() =>
    [
        new() { MaDvt = "KG", TenDvt = "Kilôgam (Kg)", MaDvtCoSo = "KG", HeSoQuyDoi = 1m, LaDvtCoSo = true, DienGiai = "Đơn vị cơ sở chuẩn dùng tính tồn kho & giá vốn" },
        new() { MaDvt = "BAO25", TenDvt = "Bao 25 Kg", MaDvtCoSo = "KG", HeSoQuyDoi = 25m, DienGiai = "Quy cách bao thức ăn thủy sản tiêu chuẩn" },
        new() { MaDvt = "BAO20", TenDvt = "Bao 20 Kg", MaDvtCoSo = "KG", HeSoQuyDoi = 20m, DienGiai = "Quy cách bao thức ăn cá biển / khoáng" },
        new() { MaDvt = "XO10", TenDvt = "Xô 10 Kg", MaDvtCoSo = "KG", HeSoQuyDoi = 10m, DienGiai = "Quy cách xô men vi sinh / chế phẩm sinh học" },
        new() { MaDvt = "TAN", TenDvt = "Tấn (1.000 Kg)", MaDvtCoSo = "KG", HeSoQuyDoi = 1000m, DienGiai = "Đơn vị mua sỉ đầu vào từ nhà máy" },
        new() { MaDvt = "PALLET40", TenDvt = "Pallet (40 Bao 25kg)", MaDvtCoSo = "KG", HeSoQuyDoi = 1000m, DienGiai = "Đơn vị xếp kho & bốc xếp xe tải" }
    ];

    private static List<LoaiSanPhamDto> CreateInitialLoaiSanPham() =>
    [
        new() { MaLoai = "TA-TOM", TenLoai = "Thức ăn Tôm (Thẻ / Sú)", DvtMacDinh = "KG", MoTa = "Thức ăn mảnh số 0, viên nổi/chìm độ đạm 38% – 43%" },
        new() { MaLoai = "TA-CA", TenLoai = "Thức ăn Cá (Tra / Rô phi / Cá biển)", DvtMacDinh = "KG", MoTa = "Thức ăn viên nổi 28% – 42% đạm cho cá nước ngọt & biển" },
        new() { MaLoai = "KHOANG-VS", TenLoai = "Khoáng tạt & Men vi sinh", DvtMacDinh = "KG", MoTa = "Chế phẩm xử lý đáy ao, tăng kiềm, khoáng đa vi lượng" },
        new() { MaLoai = "PHU-GIA", TenLoai = "Dinh dưỡng bổ sung & Vitamin", DvtMacDinh = "KG", MoTa = "Acid amin, men tiêu hóa, vitamin C trộn thức ăn" },
        new() { MaLoai = "VAT-TU", TenLoai = "Vật tư & Dụng cụ ao nuôi", DvtMacDinh = "KG", MoTa = "Nhá/vó kiểm tra thức ăn, bộ test nước, bạt lót" }
    ];

    private static List<NhaCungCapDto> CreateInitialNhaCungCap() =>
    [
        new() { MaNcc = "NCC-CP", TenCongTy = "Công ty CP Chăn Nuôi C.P. Việt Nam", MaSoThue = "3600224423", SoDienThoai = "0251-3836251", NguoiLienHe = "Anh Hoàng Minh (P. Kinh Doanh)", DiaChi = "KCN Biên Hòa II, Đồng Nai", SoHopDong = "HD-NCC-2026/CP-01", NgayHetHanHopDong = new DateTime(2026, 12, 31), NoPhaiTra = 185_000_000m, GhiChu = "Chiết khấu sản lượng cuối quý 3%" },
        new() { MaNcc = "NCC-GRO", TenCongTy = "Công ty TNHH Grobest Industrial Việt Nam", MaSoThue = "3600483910", SoDienThoai = "0251-3936888", NguoiLienHe = "Chị Thanh Thảo", DiaChi = "KCN Amata, TP. Biên Hòa, Đồng Nai", SoHopDong = "HD-NCC-2026/GRO-04", NgayHetHanHopDong = new DateTime(2026, 12, 31), NoPhaiTra = 92_400_000m, GhiChu = "Giao thẳng từ nhà máy Đồng Nai" },
        new() { MaNcc = "NCC-CAR", TenCongTy = "Công ty TNHH Cargill Việt Nam", MaSoThue = "3600233172", SoDienThoai = "028-54161500", NguoiLienHe = "Anh Quốc Bảo", DiaChi = "KCN Sóng Thần, Bình Dương", SoHopDong = "HD-NCC-2026/CAR-02", NgayHetHanHopDong = new DateTime(2027, 03, 31), NoPhaiTra = 64_000_000m, GhiChu = "Chuyên cám cá tra & rô phi" },
        new() { MaNcc = "NCC-UNI", TenCongTy = "Công ty TNHH Uni-President Việt Nam", MaSoThue = "3700360198", SoDienThoai = "0274-3790811", NguoiLienHe = "Anh Minh Trí", DiaChi = "KCN Sóng Thần II, Bình Dương", SoHopDong = "HD-NCC-2026/UNI-09", NgayHetHanHopDong = new DateTime(2026, 11, 30), NoPhaiTra = 0m, GhiChu = "Thanh toán ngay 100%" }
    ];

    private static List<CongTyVanTaiDto> CreateInitialVanTai() =>
    [
        new() { MaVanTai = "VT-MINHLONG", TenCongTy = "Chành Xe & Vận Tải Minh Long", MaSoThue = "1801542390", SoDienThoai = "0908-334-556", TenTaiXe = "Nguyễn Văn Hùng", BienSoXe = "65C-084.21 / 65C-112.09", TuyenChinh = "Đồng Nai / Bình Dương ↔ Cần Thơ - Sóc Trăng", SoHopDong = "HD-VT-2026/ML-01", CuocMacDinh = 3_200_000m, GhiChu = "Xe tải mui bạt 8 tấn – 15 tấn" },
        new() { MaVanTai = "VT-NAMBO", TenCongTy = "Công ty Vận Tải Thủy Bộ Nam Bộ", MaSoThue = "0312894511", SoDienThoai = "0913-778-902", TenTaiXe = "Trần Thanh Tùng", BienSoXe = "51D-449.18", TuyenChinh = "TP.HCM ↔ Bến Tre - Trà Vinh", SoHopDong = "HD-VT-2026/NB-03", CuocMacDinh = 2_500_000m, GhiChu = "Hỗ trợ bốc xếp tận ao" },
        new() { MaVanTai = "VT-CAMAU", TenCongTy = "Nhà Xe Phước Thành Cà Mau", MaSoThue = "2001298744", SoDienThoai = "0949-221-678", TenTaiXe = "Lê Hoàng Nam", BienSoXe = "69C-052.88", TuyenChinh = "Cần Thơ ↔ Bạc Liêu - Cà Mau", SoHopDong = "HD-VT-2026/PT-05", CuocMacDinh = 3_800_000m, GhiChu = "Chuyên tuyến vùng tôm Đầm Dơi" },
        new() { MaVanTai = "VT-NOIBO", TenCongTy = "Đội Xe Nội Bộ Công Ty", MaSoThue = "N/A", SoDienThoai = "0909-111-222", TenTaiXe = "Phạm Văn Lợi", BienSoXe = "65C-019.45", TuyenChinh = "Giao nội tỉnh Cần Thơ & Hậu Giang", SoHopDong = "NOI-BO", CuocMacDinh = 850_000m, GhiChu = "Tính chi phí nhiên liệu & phụ xe" }
    ];

    private static List<PhieuNhapKhoDto> CreateInitialPhieuNhap() =>
    [
        new()
        {
            MaPhieuNhap = "PNK-2026-001", NgayNhap = DateTime.Today.AddDays(-5),
            MaNcc = "NCC-CP", TenNcc = "Công ty CP Chăn Nuôi C.P. Việt Nam",
            SoHopDong = "HD-NCC-2026/CP-01", MaVanTai = "VT-MINHLONG",
            TenVanTai = "Chành Xe & Vận Tải Minh Long (65C-084.21)", PhiVanTai = 3_200_000m,
            MaKho = "KHO-CHINH", SoHoaDon = "HDN-2026-001",
            TrangThaiKho = "Đã nhập kho", TrangThaiThanhToan = "Thanh toán một phần",
            GhiChu = "Nhập bổ sung cám tôm thẻ đầu vụ",
            DanhSachHang =
            [
                new() { MaSanPham = "CP-9002", TenSanPham = "Thức Ăn Tôm Thẻ CP Blanca Số 2", DvtGiaoDich = "BAO25", SoLuongGiaoDich = 200m, HeSoQuyDoi = 25m, DvtCoSo = "KG", DonGiaVnd = 580_000m },
                new() { MaSanPham = "CP-9001", TenSanPham = "Thức Ăn Tôm Thẻ CP Blanca Số 0", DvtGiaoDich = "BAO25", SoLuongGiaoDich = 80m, HeSoQuyDoi = 25m, DvtCoSo = "KG", DonGiaVnd = 625_000m }
            ]
        },
        new()
        {
            MaPhieuNhap = "PNK-2026-002", NgayNhap = DateTime.Today.AddDays(-2),
            MaNcc = "NCC-CAR", TenNcc = "Công ty TNHH Cargill Việt Nam",
            SoHopDong = "HD-NCC-2026/CAR-02", MaVanTai = "VT-NAMBO",
            TenVanTai = "Công ty Vận Tải Thủy Bộ Nam Bộ (51D-449.18)", PhiVanTai = 2_500_000m,
            MaKho = "KHO-CHINH", SoHoaDon = "HDN-2026-002",
            TrangThaiKho = "Đã nhập kho", TrangThaiThanhToan = "Chưa thanh toán",
            GhiChu = "Nhập cám cá tra 28% đạm lô mới",
            DanhSachHang =
            [
                new() { MaSanPham = "CAR-TRA28", TenSanPham = "Thức Ăn Cá Tra Nổi Cargill 28%", DvtGiaoDich = "TAN", SoLuongGiaoDich = 10m, HeSoQuyDoi = 1000m, DvtCoSo = "KG", DonGiaVnd = 12_480_000m }
            ]
        }
    ];

    private static List<HoaDonMuaBanDto> CreateInitialHoaDon() =>
    [
        new() { SoHoaDon = "HDN-2026-001", LoaiHoaDon = "Hóa đơn Nhập", NgayHoaDon = DateTime.Today.AddDays(-5), MaChungTuGoc = "PNK-2026-001", MaDoiTac = "NCC-CP", TenDoiTac = "Công ty CP Chăn Nuôi C.P. Việt Nam", SoHopDong = "HD-NCC-2026/CP-01", TenVanTai = "Vận Tải Minh Long", TienHang = 166_000_000m, PhiVanTai = 3_200_000m, DaThanhToan = 100_000_000m, GhiChu = "Đã chuyển khoản đợt 1" },
        new() { SoHoaDon = "HDN-2026-002", LoaiHoaDon = "Hóa đơn Nhập", NgayHoaDon = DateTime.Today.AddDays(-2), MaChungTuGoc = "PNK-2026-002", MaDoiTac = "NCC-CAR", TenDoiTac = "Công ty TNHH Cargill Việt Nam", SoHopDong = "HD-NCC-2026/CAR-02", TenVanTai = "Vận Tải Nam Bộ", TienHang = 124_800_000m, PhiVanTai = 2_500_000m, DaThanhToan = 0m, GhiChu = "Công nợ 30 ngày theo hợp đồng" },
        new() { SoHoaDon = "HDX-2026-001", LoaiHoaDon = "Hóa đơn Xuất", NgayHoaDon = DateTime.Today.AddDays(-3), MaChungTuGoc = "DH-2026-101", MaDoiTac = "DL-MINHTUAN", TenDoiTac = "Đại lý Thủy Sản Minh Tuấn", SoHopDong = "HD-KH-2026/MT-01", TenVanTai = "Đội Xe Nội Bộ", TienHang = 77_400_000m, PhiVanTai = 850_000m, DaThanhToan = 78_250_000m, GhiChu = "Đã thu đủ tiền chuyển khoản" },
        new() { SoHoaDon = "HDX-2026-002", LoaiHoaDon = "Hóa đơn Xuất", NgayHoaDon = DateTime.Today.AddDays(-1), MaChungTuGoc = "DH-2026-102", MaDoiTac = "TR-HOANGHAI", TenDoiTac = "Trang Trại Tôm Hoàng Hải", SoHopDong = "HD-KH-2026/HH-08", TenVanTai = "Nhà Xe Phước Thành", TienHang = 54_000_000m, PhiVanTai = 1_500_000m, DaThanhToan = 20_000_000m, GhiChu = "Khách hẹn tất toán cuối tuần" }
    ];

    public Task<IReadOnlyList<DonViTinhDto>> LayDanhSachDonViTinhAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo) return Task.FromResult<IReadOnlyList<DonViTinhDto>>(_dsDonViTinh.ToList());
    }

    public Task<DonViTinhDto> LuuDonViTinhAsync(DonViTinhDto duLieu, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var ma = duLieu.MaDvt.Trim().ToUpperInvariant();
            duLieu.MaDvt = ma;
            var hienCo = _dsDonViTinh.FirstOrDefault(x => x.MaDvt.Equals(ma, StringComparison.OrdinalIgnoreCase));
            if (hienCo is not null)
            {
                hienCo.TenDvt = duLieu.TenDvt.Trim();
                hienCo.MaDvtCoSo = duLieu.MaDvtCoSo.Trim().ToUpperInvariant();
                hienCo.HeSoQuyDoi = Math.Max(0.001m, duLieu.HeSoQuyDoi);
                hienCo.DienGiai = duLieu.DienGiai.Trim();
                hienCo.LaDvtCoSo = duLieu.LaDvtCoSo;
                hienCo.DangHoatDong = duLieu.DangHoatDong;
                return Task.FromResult(hienCo);
            }
            _dsDonViTinh.Add(duLieu);
            return Task.FromResult(duLieu);
        }
    }

    public Task<bool> XoaDonViTinhAsync(string maDvt, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var muc = _dsDonViTinh.FirstOrDefault(x => x.MaDvt.Equals(maDvt, StringComparison.OrdinalIgnoreCase));
            if (muc is null || muc.LaDvtCoSo) return Task.FromResult(false);

            _dsDonViTinh.Remove(muc);

            // Chuyển các Loại sản phẩm đang tham chiếu về ĐVT cơ sở để tránh dữ liệu mồ côi
            foreach (var loai in _dsLoaiSanPham.Where(l => l.DvtMacDinh.Equals(muc.MaDvt, StringComparison.OrdinalIgnoreCase)))
            {
                loai.DvtMacDinh = muc.MaDvtCoSo;
            }

            logger.LogInformation("Đã xóa ĐVT {MaDvt} và cập nhật tham chiếu về {MaDvtCoSo}.", muc.MaDvt, muc.MaDvtCoSo);
            return Task.FromResult(true);
        }
    }

    public Task<IReadOnlyList<LoaiSanPhamDto>> LayDanhSachLoaiSanPhamAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo) return Task.FromResult<IReadOnlyList<LoaiSanPhamDto>>(_dsLoaiSanPham.ToList());
    }

    public Task<LoaiSanPhamDto> LuuLoaiSanPhamAsync(LoaiSanPhamDto duLieu, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var ma = duLieu.MaLoai.Trim().ToUpperInvariant();
            duLieu.MaLoai = ma;
            var hienCo = _dsLoaiSanPham.FirstOrDefault(x => x.MaLoai.Equals(ma, StringComparison.OrdinalIgnoreCase));
            if (hienCo is not null)
            {
                hienCo.TenLoai = duLieu.TenLoai.Trim();
                hienCo.DvtMacDinh = duLieu.DvtMacDinh.Trim().ToUpperInvariant();
                hienCo.MoTa = duLieu.MoTa.Trim();
                hienCo.DangHoatDong = duLieu.DangHoatDong;
                return Task.FromResult(hienCo);
            }
            _dsLoaiSanPham.Add(duLieu);
            return Task.FromResult(duLieu);
        }
    }

    public Task<bool> XoaLoaiSanPhamAsync(string maLoai, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var muc = _dsLoaiSanPham.FirstOrDefault(x => x.MaLoai.Equals(maLoai, StringComparison.OrdinalIgnoreCase));
            if (muc is null) return Task.FromResult(false);
            _dsLoaiSanPham.Remove(muc);
            return Task.FromResult(true);
        }
    }

    public Task<IReadOnlyList<NhaCungCapDto>> LayDanhSachNhaCungCapAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo) return Task.FromResult<IReadOnlyList<NhaCungCapDto>>(_dsNhaCungCap.ToList());
    }

    public Task<NhaCungCapDto> LuuNhaCungCapAsync(NhaCungCapDto duLieu, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var ma = string.IsNullOrWhiteSpace(duLieu.MaNcc)
                ? $"NCC-{_dsNhaCungCap.Count + 1:D3}"
                : duLieu.MaNcc.Trim().ToUpperInvariant();
            duLieu.MaNcc = ma;
            var hienCo = _dsNhaCungCap.FirstOrDefault(x => x.MaNcc.Equals(ma, StringComparison.OrdinalIgnoreCase));
            if (hienCo is not null)
            {
                hienCo.TenCongTy = duLieu.TenCongTy.Trim();
                hienCo.MaSoThue = duLieu.MaSoThue.Trim();
                hienCo.SoDienThoai = duLieu.SoDienThoai.Trim();
                hienCo.NguoiLienHe = duLieu.NguoiLienHe.Trim();
                hienCo.DiaChi = duLieu.DiaChi.Trim();
                hienCo.SoHopDong = duLieu.SoHopDong.Trim();
                hienCo.NgayHetHanHopDong = duLieu.NgayHetHanHopDong;
                hienCo.NoPhaiTra = duLieu.NoPhaiTra;
                hienCo.GhiChu = duLieu.GhiChu.Trim();
                return Task.FromResult(hienCo);
            }
            _dsNhaCungCap.Insert(0, duLieu);
            return Task.FromResult(duLieu);
        }
    }

    public async Task<bool> XoaNhaCungCapAsync(string maNcc, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        NhaCungCapDto? muc;
        List<string> dsMaPhieuNhap;
        int soHoaDonDaXoa;

        lock (_khoaDongBo)
        {
            muc = _dsNhaCungCap.FirstOrDefault(x => x.MaNcc.Equals(maNcc, StringComparison.OrdinalIgnoreCase));
            if (muc is null) return false;

            _dsNhaCungCap.Remove(muc);

            var phieuCuaNcc = _dsPhieuNhap
                .Where(p => p.MaNcc.Equals(muc.MaNcc, StringComparison.OrdinalIgnoreCase))
                .ToList();
            dsMaPhieuNhap = phieuCuaNcc.Select(p => p.MaPhieuNhap).ToList();
            foreach (var p in phieuCuaNcc)
            {
                _dsPhieuNhap.Remove(p);
            }

            soHoaDonDaXoa = _dsHoaDon.RemoveAll(h =>
                h.MaDoiTac.Equals(muc.MaNcc, StringComparison.OrdinalIgnoreCase) ||
                dsMaPhieuNhap.Contains(h.MaChungTuGoc, StringComparer.OrdinalIgnoreCase));
        }

        foreach (var maPhieu in dsMaPhieuNhap)
        {
            await dichVuKhoPhanPhoi.DeleteLotsByPrefixAsync($"LOT-{maPhieu}-", cancellationToken);
        }

        logger.LogInformation("Đã xóa NCC {MaNcc} và cascade {PhieuCount} phiếu nhập, {HoaDonCount} hóa đơn.", muc.MaNcc, dsMaPhieuNhap.Count, soHoaDonDaXoa);
        return true;
    }

    public Task<IReadOnlyList<CongTyVanTaiDto>> LayDanhSachVanTaiAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo) return Task.FromResult<IReadOnlyList<CongTyVanTaiDto>>(_dsVanTai.ToList());
    }

    public Task<CongTyVanTaiDto> LuuVanTaiAsync(CongTyVanTaiDto duLieu, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var ma = string.IsNullOrWhiteSpace(duLieu.MaVanTai)
                ? $"VT-{_dsVanTai.Count + 1:D3}"
                : duLieu.MaVanTai.Trim().ToUpperInvariant();
            duLieu.MaVanTai = ma;
            var hienCo = _dsVanTai.FirstOrDefault(x => x.MaVanTai.Equals(ma, StringComparison.OrdinalIgnoreCase));
            if (hienCo is not null)
            {
                hienCo.TenCongTy = duLieu.TenCongTy.Trim();
                hienCo.MaSoThue = duLieu.MaSoThue.Trim();
                hienCo.SoDienThoai = duLieu.SoDienThoai.Trim();
                hienCo.TenTaiXe = duLieu.TenTaiXe.Trim();
                hienCo.BienSoXe = duLieu.BienSoXe.Trim();
                hienCo.TuyenChinh = duLieu.TuyenChinh.Trim();
                hienCo.SoHopDong = duLieu.SoHopDong.Trim();
                hienCo.CuocMacDinh = duLieu.CuocMacDinh;
                hienCo.GhiChu = duLieu.GhiChu.Trim();
                return Task.FromResult(hienCo);
            }
            _dsVanTai.Insert(0, duLieu);
            return Task.FromResult(duLieu);
        }
    }

    public Task<bool> XoaVanTaiAsync(string maVanTai, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var muc = _dsVanTai.FirstOrDefault(x => x.MaVanTai.Equals(maVanTai, StringComparison.OrdinalIgnoreCase));
            if (muc is null) return Task.FromResult(false);

            _dsVanTai.Remove(muc);
            foreach (var phieu in _dsPhieuNhap.Where(p => p.MaVanTai.Equals(muc.MaVanTai, StringComparison.OrdinalIgnoreCase)))
            {
                phieu.MaVanTai = string.Empty;
                phieu.TenVanTai = "(Đã xóa đơn vị vận tải)";
            }

            return Task.FromResult(true);
        }
    }

    public Task<IReadOnlyList<PhieuNhapKhoDto>> LayDanhSachPhieuNhapAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo) return Task.FromResult<IReadOnlyList<PhieuNhapKhoDto>>(_dsPhieuNhap.OrderByDescending(x => x.NgayNhap).ToList());
    }

    public async Task<PhieuNhapKhoDto> TaoPhieuNhapKhoAsync(PhieuNhapKhoDto duLieu, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var soThuTu = _dsPhieuNhap.Count + 1;
            duLieu.MaPhieuNhap = string.IsNullOrWhiteSpace(duLieu.MaPhieuNhap) ? $"PNK-2026-{soThuTu:D3}" : duLieu.MaPhieuNhap.Trim().ToUpperInvariant();
            duLieu.SoHoaDon = string.IsNullOrWhiteSpace(duLieu.SoHoaDon) ? $"HDN-2026-{soThuTu:D3}" : duLieu.SoHoaDon.Trim().ToUpperInvariant();
            if (duLieu.NgayNhap == default) duLieu.NgayNhap = DateTime.Today;
            _dsPhieuNhap.Insert(0, duLieu);

            // Tự động sinh Hóa đơn Nhập (VND + Phí vận tải)
            _dsHoaDon.Insert(0, new HoaDonMuaBanDto
            {
                SoHoaDon = duLieu.SoHoaDon,
                LoaiHoaDon = "Hóa đơn Nhập",
                NgayHoaDon = duLieu.NgayNhap,
                MaChungTuGoc = duLieu.MaPhieuNhap,
                MaDoiTac = duLieu.MaNcc,
                TenDoiTac = duLieu.TenNcc,
                SoHopDong = duLieu.SoHopDong,
                TenVanTai = duLieu.TenVanTai,
                TienHang = duLieu.TongTienHang,
                PhiVanTai = duLieu.PhiVanTai,
                DaThanhToan = 0m,
                GhiChu = $"Tự động tạo từ phiếu nhập {duLieu.MaPhieuNhap}"
            });

            var nhaCungCap = _dsNhaCungCap.FirstOrDefault(s => s.MaNcc.Equals(duLieu.MaNcc, StringComparison.OrdinalIgnoreCase));
            if (nhaCungCap is not null)
                nhaCungCap.NoPhaiTra += duLieu.TongTienHang;
        }

        // Đồng bộ cộng tồn kho theo đơn vị cơ sở (Kg -> quy về Bao 25kg)
        foreach (var dong in duLieu.DanhSachHang)
        {
            var soBao = (int)Math.Max(1, Math.Round(dong.SoLuongCoSo / 25m));
            await dichVuKhoPhanPhoi.CreateLotAsync(new FeedWarehouseLotDto
            {
                LotCode = $"LOT-{duLieu.MaPhieuNhap}-{dong.MaSanPham}",
                WarehouseCode = duLieu.MaKho,
                Sku = dong.MaSanPham,
                ProductName = dong.TenSanPham,
                WeightKgPerUnit = 25m,
                QuantityBags = soBao,
                ManufactureDate = duLieu.NgayNhap,
                ExpiryDate = duLieu.NgayNhap.AddDays(90)
            }, cancellationToken);
        }

        return duLieu;
    }

    public async Task<bool> XoaPhieuNhapKhoAsync(string maPhieuNhap, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        PhieuNhapKhoDto? muc;
        int soHoaDonDaXoa;

        lock (_khoaDongBo)
        {
            muc = _dsPhieuNhap.FirstOrDefault(x => x.MaPhieuNhap.Equals(maPhieuNhap, StringComparison.OrdinalIgnoreCase));
            if (muc is null) return false;

            _dsPhieuNhap.Remove(muc);

            // Xóa đồng bộ hóa đơn nhập gắn với phiếu nhập này
            soHoaDonDaXoa = _dsHoaDon.RemoveAll(h =>
                h.MaChungTuGoc.Equals(muc.MaPhieuNhap, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(muc.SoHoaDon) && h.SoHoaDon.Equals(muc.SoHoaDon, StringComparison.OrdinalIgnoreCase)));

            // Hoàn trừ công nợ phải trả nhà cung cấp
            var nhaCungCap = _dsNhaCungCap.FirstOrDefault(s => s.MaNcc.Equals(muc.MaNcc, StringComparison.OrdinalIgnoreCase));
            if (nhaCungCap is not null)
            {
                nhaCungCap.NoPhaiTra = Math.Max(0m, nhaCungCap.NoPhaiTra - muc.TongTienHang);
            }
        }

        var soLoDaXoa = await dichVuKhoPhanPhoi.DeleteLotsByPrefixAsync($"LOT-{muc.MaPhieuNhap}-", cancellationToken);
        logger.LogInformation("Đã xóa phiếu nhập {MaPhieuNhap} và cascade {HoaDonCount} hóa đơn, {LotCount} lô kho.", muc.MaPhieuNhap, soHoaDonDaXoa, soLoDaXoa);
        return true;
    }

    public Task<IReadOnlyList<HoaDonMuaBanDto>> LayDanhSachHoaDonAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo) return Task.FromResult<IReadOnlyList<HoaDonMuaBanDto>>(_dsHoaDon.OrderByDescending(x => x.NgayHoaDon).ToList());
    }

    public Task<HoaDonMuaBanDto> TaoHoaDonAsync(HoaDonMuaBanDto duLieu, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var tienTo = duLieu.LoaiHoaDon.Contains("Nhập") ? "HDN" : "HDX";
            duLieu.SoHoaDon = string.IsNullOrWhiteSpace(duLieu.SoHoaDon)
                ? $"{tienTo}-2026-{_dsHoaDon.Count + 1:D3}"
                : duLieu.SoHoaDon.Trim().ToUpperInvariant();
            if (duLieu.NgayHoaDon == default) duLieu.NgayHoaDon = DateTime.Today;
            _dsHoaDon.Insert(0, duLieu);
            return Task.FromResult(duLieu);
        }
    }

    public Task<HoaDonMuaBanDto?> GhiNhanThanhToanHoaDonAsync(string soHoaDon, decimal soTien, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var hoaDon = _dsHoaDon.FirstOrDefault(x => x.SoHoaDon.Equals(soHoaDon, StringComparison.OrdinalIgnoreCase));
            if (hoaDon is null) return Task.FromResult<HoaDonMuaBanDto?>(null);
            hoaDon.DaThanhToan = Math.Min(hoaDon.TongCong, hoaDon.DaThanhToan + Math.Max(0m, soTien));

            var phieuNhap = _dsPhieuNhap.FirstOrDefault(r => r.SoHoaDon.Equals(soHoaDon, StringComparison.OrdinalIgnoreCase));
            if (phieuNhap is not null)
                phieuNhap.TrangThaiThanhToan = hoaDon.TrangThaiThanhToan;

            return Task.FromResult<HoaDonMuaBanDto?>(hoaDon);
        }
    }

    public Task<int> XoaHoaDonTheoChungTuHoacDoiTacAsync(string? maChungTuGoc, string? maDoiTac, string? tenDoiTac, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_khoaDongBo)
        {
            var removed = _dsHoaDon.RemoveAll(h =>
                (!string.IsNullOrWhiteSpace(maChungTuGoc) && h.MaChungTuGoc.Equals(maChungTuGoc, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(maDoiTac) && h.MaDoiTac.Equals(maDoiTac, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(tenDoiTac) && h.TenDoiTac.Equals(tenDoiTac, StringComparison.OrdinalIgnoreCase)));
            return Task.FromResult(removed);
        }
    }
}
