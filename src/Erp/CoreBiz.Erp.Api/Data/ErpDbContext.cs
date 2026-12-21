using CoreBiz.Erp.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreBiz.Erp.Api.Data;

/// <summary>
/// DbContext ánh xạ 16 bảng tiếng Việt không dấu (snake_case).
/// Toàn bộ Entity kế thừa BaseEntity nên tự động có khóa chính `key` (string Guid "N" 32 ký tự không trùng).
/// Không tạo Foreign Key dưới DB (ràng buộc cha-con & Cascade Delete xử lý trong Transaction ở Service C#).
/// </summary>
public class ErpDbContext(DbContextOptions<ErpDbContext> options) : DbContext(options)
{
    public DbSet<DonViTinhEntity> DonViTinh => Set<DonViTinhEntity>();
    public DbSet<LoaiSanPhamEntity> LoaiSanPham => Set<LoaiSanPhamEntity>();
    public DbSet<NhaCungCapEntity> NhaCungCap => Set<NhaCungCapEntity>();
    public DbSet<CongTyVanTaiEntity> CongTyVanTai => Set<CongTyVanTaiEntity>();
    public DbSet<SanPhamThucAnEntity> SanPhamThucAn => Set<SanPhamThucAnEntity>();
    public DbSet<KhachHangPhanPhoiEntity> KhachHangPhanPhoi => Set<KhachHangPhanPhoiEntity>();
    public DbSet<LoTonKhoEntity> LoTonKho => Set<LoTonKhoEntity>();
    public DbSet<DonBanHangEntity> DonBanHang => Set<DonBanHangEntity>();
    public DbSet<ChiTietDonBanHangEntity> ChiTietDonBanHang => Set<ChiTietDonBanHangEntity>();
    public DbSet<PhieuThuHoCodEntity> PhieuThuHoCod => Set<PhieuThuHoCodEntity>();
    public DbSet<ChuyenXeGiaoHangEntity> ChuyenXeGiaoHang => Set<ChuyenXeGiaoHangEntity>();
    public DbSet<PhieuNhapKhoEntity> PhieuNhapKho => Set<PhieuNhapKhoEntity>();
    public DbSet<ChiTietPhieuNhapKhoEntity> ChiTietPhieuNhapKho => Set<ChiTietPhieuNhapKhoEntity>();
    public DbSet<HoaDonMuaBanEntity> HoaDonMuaBan => Set<HoaDonMuaBanEntity>();
    public DbSet<KhoaKyKeToanEntity> KhoaKyKeToan => Set<KhoaKyKeToanEntity>();
    public DbSet<NhatKyHeThongEntity> NhatKyHeThong => Set<NhatKyHeThongEntity>();

    public override int SaveChanges()
    {
        EnsureEntityKeys();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        EnsureEntityKeys();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void EnsureEntityKeys()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>().Where(e => e.State == EntityState.Added))
        {
            entry.Entity.EnsureKey();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DonViTinhEntity>(e =>
        {
            e.ToTable("don_vi_tinh", "public");
            e.HasIndex(x => x.MaDvt)
                .IsUnique()
                .HasDatabaseName("IX_don_vi_tinh_ma_dvt_hieu_luc")
                .HasFilter("dang_hoat_dong = true");
            e.Property(x => x.MaDvt).HasColumnName("ma_dvt");
            e.Property(x => x.TenDvt).HasColumnName("ten_dvt");
            e.Property(x => x.MaDvtCoSo).HasColumnName("ma_dvt_co_so");
            e.Property(x => x.HeSoQuyDoi).HasColumnName("he_so_quy_doi");
            e.Property(x => x.DienGiai).HasColumnName("dien_giai");
            e.Property(x => x.LaDvtCoSo).HasColumnName("la_dvt_co_so");
            e.Property(x => x.DangHoatDong).HasColumnName("dang_hoat_dong");
            e.Property(x => x.LaBanLichSu).HasColumnName("la_ban_lich_su");
            e.Property(x => x.NgayHieuLuc).HasColumnName("ngay_hieu_luc");
        });

        modelBuilder.Entity<LoaiSanPhamEntity>(e =>
        {
            e.ToTable("loai_san_pham", "public");
            e.HasIndex(x => x.MaLoai).IsUnique();
            e.HasIndex(x => x.DvtMacDinh);
            e.Property(x => x.MaLoai).HasColumnName("ma_loai");
            e.Property(x => x.TenLoai).HasColumnName("ten_loai");
            e.Property(x => x.DvtMacDinh).HasColumnName("dvt_mac_dinh");
            e.Property(x => x.MoTa).HasColumnName("mo_ta");
            e.Property(x => x.DangHoatDong).HasColumnName("dang_hoat_dong");
        });

        modelBuilder.Entity<NhaCungCapEntity>(e =>
        {
            e.ToTable("nha_cung_cap", "public");
            e.HasIndex(x => x.MaNcc).IsUnique();
            e.Property(x => x.MaNcc).HasColumnName("ma_ncc");
            e.Property(x => x.TenCongTy).HasColumnName("ten_cong_ty");
            e.Property(x => x.MaSoThue).HasColumnName("ma_so_thue");
            e.Property(x => x.SoDienThoai).HasColumnName("so_dien_thoai");
            e.Property(x => x.NguoiLienHe).HasColumnName("nguoi_lien_he");
            e.Property(x => x.DiaChi).HasColumnName("dia_chi");
            e.Property(x => x.SoHopDong).HasColumnName("so_hop_dong");
            e.Property(x => x.NgayHetHanHopDong).HasColumnName("ngay_het_han_hop_dong");
            e.Property(x => x.NoPhaiTra).HasColumnName("no_phai_tra");
            e.Property(x => x.GhiChu).HasColumnName("ghi_chu");
            e.Property(x => x.DangHoatDong).HasColumnName("dang_hoat_dong");
        });

        modelBuilder.Entity<CongTyVanTaiEntity>(e =>
        {
            e.ToTable("cong_ty_van_tai", "public");
            e.HasIndex(x => x.MaVanTai).IsUnique();
            e.Property(x => x.MaVanTai).HasColumnName("ma_van_tai");
            e.Property(x => x.TenCongTy).HasColumnName("ten_cong_ty");
            e.Property(x => x.MaSoThue).HasColumnName("ma_so_thue");
            e.Property(x => x.SoDienThoai).HasColumnName("so_dien_thoai");
            e.Property(x => x.TenTaiXe).HasColumnName("ten_tai_xe");
            e.Property(x => x.BienSoXe).HasColumnName("bien_so_xe");
            e.Property(x => x.TuyenChinh).HasColumnName("tuyen_chinh");
            e.Property(x => x.SoHopDong).HasColumnName("so_hop_dong");
            e.Property(x => x.CuocMacDinh).HasColumnName("cuoc_mac_dinh");
            e.Property(x => x.GhiChu).HasColumnName("ghi_chu");
            e.Property(x => x.DangHoatDong).HasColumnName("dang_hoat_dong");
        });

        modelBuilder.Entity<SanPhamThucAnEntity>(e =>
        {
            e.ToTable("san_pham_thuc_an", "public");
            e.HasIndex(x => x.MaSanPham)
                .IsUnique()
                .HasDatabaseName("IX_san_pham_thuc_an_ma_san_pham_hieu_luc")
                .HasFilter("dang_hoat_dong = true");
            e.HasIndex(x => x.MaLoai);
            e.Property(x => x.MaSanPham).HasColumnName("ma_san_pham");
            e.Property(x => x.TenSanPham).HasColumnName("ten_san_pham");
            e.Property(x => x.MaLoai).HasColumnName("ma_loai");
            e.Property(x => x.ThuongHieu).HasColumnName("thuong_hieu");
            e.Property(x => x.DoiTuongNuoi).HasColumnName("doi_tuong_nuoi");
            e.Property(x => x.DonViTinh).HasColumnName("don_vi_tinh");
            e.Property(x => x.MaDvtCoSo).HasColumnName("ma_dvt_co_so");
            e.Property(x => x.TrongLuongKg).HasColumnName("trong_luong_kg");
            e.Property(x => x.SoHopDong).HasColumnName("so_hop_dong");
            e.Property(x => x.ThongTinChiTiet).HasColumnName("thong_tin_chi_tiet");
            e.Property(x => x.LaPhiCam).HasColumnName("la_phi_cam");
            e.Property(x => x.CoVien).HasColumnName("co_vien");
            e.Property(x => x.DoDamPhanTram).HasColumnName("do_dam_phan_tram");
            e.Property(x => x.GiaVon).HasColumnName("gia_von");
            e.Property(x => x.GiaBan).HasColumnName("gia_ban");
            e.Property(x => x.TonToiThieuBao).HasColumnName("ton_toi_thieu_bao");
            e.Property(x => x.DangHoatDong).HasColumnName("dang_hoat_dong");
            e.Property(x => x.LaBanLichSu).HasColumnName("la_ban_lich_su");
            e.Property(x => x.NgayHieuLuc).HasColumnName("ngay_hieu_luc");
        });

        modelBuilder.Entity<KhachHangPhanPhoiEntity>(e =>
        {
            e.ToTable("khach_hang_phan_phoi", "public");
            e.HasIndex(x => x.MaKhachHang).IsUnique();
            e.Property(x => x.MaKhachHang).HasColumnName("ma_khach_hang");
            e.Property(x => x.TenKhachHang).HasColumnName("ten_khach_hang");
            e.Property(x => x.MaSoThue).HasColumnName("ma_so_thue");
            e.Property(x => x.SoHopDong).HasColumnName("so_hop_dong");
            e.Property(x => x.DiaChi).HasColumnName("dia_chi");
            e.Property(x => x.NhomKhachHang).HasColumnName("nhom_khach_hang");
            e.Property(x => x.SoZalo).HasColumnName("so_zalo");
            e.Property(x => x.TuyenBanHang).HasColumnName("tuyen_ban_hang");
            e.Property(x => x.NhanVienPhuTrach).HasColumnName("nhan_vien_phu_trach");
            e.Property(x => x.NhomGia).HasColumnName("nhom_gia");
            e.Property(x => x.HanMucCongNo).HasColumnName("han_muc_cong_no");
            e.Property(x => x.CongNoHienTai).HasColumnName("cong_no_hien_tai");
            e.Property(x => x.SoNgayNo).HasColumnName("so_ngay_no");
            e.Property(x => x.SoNgayQuaHan).HasColumnName("so_ngay_qua_han");
            e.Property(x => x.DanhSachMaAo).HasColumnName("danh_sach_ma_ao");
        });

        modelBuilder.Entity<LoTonKhoEntity>(e =>
        {
            e.ToTable("lo_ton_kho", "public");
            e.HasIndex(x => x.MaLo).IsUnique();
            e.HasIndex(x => x.MaSanPham);
            e.HasIndex(x => new { x.MaKho, x.HanSuDung });
            e.Property(x => x.MaLo).HasColumnName("ma_lo");
            e.Property(x => x.MaKho).HasColumnName("ma_kho");
            e.Property(x => x.MaSanPham).HasColumnName("ma_san_pham");
            e.Property(x => x.TenSanPham).HasColumnName("ten_san_pham");
            e.Property(x => x.TrongLuongKg).HasColumnName("trong_luong_kg");
            e.Property(x => x.LaPhiCam).HasColumnName("la_phi_cam");
            e.Property(x => x.SoLuongBao).HasColumnName("so_luong_bao");
            e.Property(x => x.NgaySanXuat).HasColumnName("ngay_san_xuat");
            e.Property(x => x.HanSuDung).HasColumnName("han_su_dung");
        });

        modelBuilder.Entity<DonBanHangEntity>(e =>
        {
            e.ToTable("don_ban_hang", "public");
            e.HasIndex(x => x.MaDonHang).IsUnique();
            e.HasIndex(x => x.MaKhachHang);
            e.HasIndex(x => x.NgayDatHang);
            e.Property(x => x.MaDonHang).HasColumnName("ma_don_hang");
            e.Property(x => x.LoaiDonHang).HasColumnName("loai_don_hang");
            e.Property(x => x.NgayDatHang).HasColumnName("ngay_dat_hang");
            e.Property(x => x.MaKhachHang).HasColumnName("ma_khach_hang");
            e.Property(x => x.TenKhachHang).HasColumnName("ten_khach_hang");
            e.Property(x => x.MaAoNuoi).HasColumnName("ma_ao_nuoi");
            e.Property(x => x.TenNhaMay).HasColumnName("ten_nha_may");
            e.Property(x => x.MaKho).HasColumnName("ma_kho");
            e.Property(x => x.BienSoXe).HasColumnName("bien_so_xe");
            e.Property(x => x.PhiVanChuyen).HasColumnName("phi_van_chuyen");
            e.Property(x => x.CoHoaDonNhaMay).HasColumnName("co_hoa_don_nha_may");
            e.Property(x => x.VuotHanMucCongNo).HasColumnName("vuot_han_muc_cong_no");
            e.Property(x => x.TrangThai).HasColumnName("trang_thai");
            e.Property(x => x.GhiChu).HasColumnName("ghi_chu");
        });

        modelBuilder.Entity<ChiTietDonBanHangEntity>(e =>
        {
            e.ToTable("chi_tiet_don_ban_hang", "public");
            e.HasIndex(x => x.MaDonHang);
            e.HasIndex(x => x.MaSanPham);
            e.Property(x => x.MaDonHang).HasColumnName("ma_don_hang");
            e.Property(x => x.MaSanPham).HasColumnName("ma_san_pham");
            e.Property(x => x.TenSanPham).HasColumnName("ten_san_pham");
            e.Property(x => x.SoLuongBao).HasColumnName("so_luong_bao");
            e.Property(x => x.TrongLuongKg).HasColumnName("trong_luong_kg");
            e.Property(x => x.LaPhiCam).HasColumnName("la_phi_cam");
            e.Property(x => x.DonGia).HasColumnName("don_gia");
            e.Property(x => x.ChietKhauTrucTiepMoiBao).HasColumnName("chiet_khau_truc_tiep_moi_bao");
            e.Property(x => x.LaHangTang).HasColumnName("la_hang_tang");
        });

        modelBuilder.Entity<PhieuThuHoCodEntity>(e =>
        {
            e.ToTable("phieu_thu_ho_cod", "public");
            e.HasIndex(x => x.MaPhieuCod).IsUnique();
            e.HasIndex(x => x.MaDonHang);
            e.Property(x => x.MaPhieuCod).HasColumnName("ma_phieu_cod");
            e.Property(x => x.MaDonHang).HasColumnName("ma_don_hang");
            e.Property(x => x.TenKhachHang).HasColumnName("ten_khach_hang");
            e.Property(x => x.NguoiThuTien).HasColumnName("nguoi_thu_tien");
            e.Property(x => x.SoTien).HasColumnName("so_tien");
            e.Property(x => x.ThoiGianThu).HasColumnName("thoi_gian_thu");
            e.Property(x => x.TrangThai).HasColumnName("trang_thai");
        });

        modelBuilder.Entity<ChuyenXeGiaoHangEntity>(e =>
        {
            e.ToTable("chuyen_xe_giao_hang", "public");
            e.HasIndex(x => x.MaChuyenXe).IsUnique();
            e.Property(x => x.MaChuyenXe).HasColumnName("ma_chuyen_xe");
            e.Property(x => x.NgayGiaoHang).HasColumnName("ngay_giao_hang");
            e.Property(x => x.LoaiPhuongTien).HasColumnName("loai_phuong_tien");
            e.Property(x => x.BienSoXe).HasColumnName("bien_so_xe");
            e.Property(x => x.TenTaiXe).HasColumnName("ten_tai_xe");
            e.Property(x => x.TuyenDuong).HasColumnName("tuyen_duong");
            e.Property(x => x.TaiTrongToiDaTan).HasColumnName("tai_trong_toi_da_tan");
            e.Property(x => x.TaiTrongDaXepTan).HasColumnName("tai_trong_da_xep_tan");
            e.Property(x => x.DanhSachMaDonHang).HasColumnName("danh_sach_ma_don_hang");
            e.Property(x => x.ChiPhiVanTai).HasColumnName("chi_phi_van_tai");
            e.Property(x => x.DonGiaBocXepMoiTan).HasColumnName("don_gia_boc_xep_moi_tan");
            e.Property(x => x.DaXacNhanEpod).HasColumnName("da_xac_nhan_epod");
            e.Property(x => x.TrangThai).HasColumnName("trang_thai");
        });

        modelBuilder.Entity<PhieuNhapKhoEntity>(e =>
        {
            e.ToTable("phieu_nhap_kho", "public");
            e.HasIndex(x => x.MaPhieuNhap).IsUnique();
            e.HasIndex(x => x.MaNcc);
            e.HasIndex(x => x.MaVanTai);
            e.Property(x => x.MaPhieuNhap).HasColumnName("ma_phieu_nhap");
            e.Property(x => x.NgayNhap).HasColumnName("ngay_nhap");
            e.Property(x => x.MaNcc).HasColumnName("ma_ncc");
            e.Property(x => x.TenNcc).HasColumnName("ten_ncc");
            e.Property(x => x.SoHopDong).HasColumnName("so_hop_dong");
            e.Property(x => x.MaVanTai).HasColumnName("ma_van_tai");
            e.Property(x => x.TenVanTai).HasColumnName("ten_van_tai");
            e.Property(x => x.PhiVanTai).HasColumnName("phi_van_tai");
            e.Property(x => x.MaKho).HasColumnName("ma_kho");
            e.Property(x => x.SoHoaDon).HasColumnName("so_hoa_don");
            e.Property(x => x.TrangThaiKho).HasColumnName("trang_thai_kho");
            e.Property(x => x.TrangThaiThanhToan).HasColumnName("trang_thai_thanh_toan");
            e.Property(x => x.GhiChu).HasColumnName("ghi_chu");
        });

        modelBuilder.Entity<ChiTietPhieuNhapKhoEntity>(e =>
        {
            e.ToTable("chi_tiet_phieu_nhap_kho", "public");
            e.HasIndex(x => x.MaPhieuNhap);
            e.Property(x => x.MaPhieuNhap).HasColumnName("ma_phieu_nhap");
            e.Property(x => x.MaSanPham).HasColumnName("ma_san_pham");
            e.Property(x => x.TenSanPham).HasColumnName("ten_san_pham");
            e.Property(x => x.DvtGiaoDich).HasColumnName("dvt_giao_dich");
            e.Property(x => x.SoLuongGiaoDich).HasColumnName("so_luong_giao_dich");
            e.Property(x => x.HeSoQuyDoi).HasColumnName("he_so_quy_doi");
            e.Property(x => x.DvtCoSo).HasColumnName("dvt_co_so");
            e.Property(x => x.DonGiaVnd).HasColumnName("don_gia_vnd");
        });

        modelBuilder.Entity<HoaDonMuaBanEntity>(e =>
        {
            e.ToTable("hoa_don_mua_ban", "public");
            e.HasIndex(x => x.SoHoaDon).IsUnique();
            e.HasIndex(x => x.MaChungTuGoc);
            e.HasIndex(x => x.MaDoiTac);
            e.Property(x => x.SoHoaDon).HasColumnName("so_hoa_don");
            e.Property(x => x.LoaiHoaDon).HasColumnName("loai_hoa_don");
            e.Property(x => x.NgayHoaDon).HasColumnName("ngay_hoa_don");
            e.Property(x => x.MaChungTuGoc).HasColumnName("ma_chung_tu_goc");
            e.Property(x => x.MaDoiTac).HasColumnName("ma_doi_tac");
            e.Property(x => x.TenDoiTac).HasColumnName("ten_doi_tac");
            e.Property(x => x.SoHopDong).HasColumnName("so_hop_dong");
            e.Property(x => x.TenVanTai).HasColumnName("ten_van_tai");
            e.Property(x => x.TienHang).HasColumnName("tien_hang");
            e.Property(x => x.PhiVanTai).HasColumnName("phi_van_tai");
            e.Property(x => x.DaThanhToan).HasColumnName("da_thanh_toan");
            e.Property(x => x.GhiChu).HasColumnName("ghi_chu");
        });

        modelBuilder.Entity<KhoaKyKeToanEntity>(e =>
        {
            e.ToTable("khoa_ky_ke_toan", "public");
            e.Property(x => x.DaKhoaSo).HasColumnName("da_khoa_so");
            e.Property(x => x.KhoaDenKy).HasColumnName("khoa_den_ky");
            e.Property(x => x.NguoiCapNhat).HasColumnName("nguoi_cap_nhat");
            e.Property(x => x.ThoiGianCapNhat).HasColumnName("thoi_gian_cap_nhat");
        });

        modelBuilder.Entity<NhatKyHeThongEntity>(e =>
        {
            e.ToTable("nhat_ky_he_thong", "public");
            e.HasIndex(x => x.ThoiGian);
            e.Property(x => x.ThoiGian).HasColumnName("thoi_gian");
            e.Property(x => x.NguoiThucHien).HasColumnName("nguoi_thuc_hien");
            e.Property(x => x.PhanHe).HasColumnName("phan_he");
            e.Property(x => x.HanhDong).HasColumnName("hanh_dong");
            e.Property(x => x.ChiTiet).HasColumnName("chi_tiet");
        });

        // Tự động cấu hình Primary Key `key` (string Guid "N") cho mọi Entity kế thừa BaseEntity
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType).HasKey(nameof(BaseEntity.Key));
                modelBuilder.Entity(entityType.ClrType)
                    .Property(nameof(BaseEntity.Key))
                    .HasColumnName("key")
                    .HasMaxLength(32)
                    .IsRequired()
                    .ValueGeneratedNever();
            }
        }
    }
}
