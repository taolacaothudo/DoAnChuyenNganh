using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebsiteLinhKienPC.Models;

public partial class QlLinhKienMayTinhContext : DbContext
{
    public QlLinhKienMayTinhContext()
    {
    }

    public QlLinhKienMayTinhContext(DbContextOptions<QlLinhKienMayTinhContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CauHinhPc> CauHinhPcs { get; set; }

    public virtual DbSet<ChiTietCauHinh> ChiTietCauHinhs { get; set; }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<DanhGia> DanhGia { get; set; }

    public virtual DbSet<DanhMuc> DanhMucs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<GioHang> GioHangs { get; set; }

    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

    public virtual DbSet<NhaCungCap> NhaCungCaps { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<ThongSoKyThuat> ThongSoKyThuats { get; set; }

    public virtual DbSet<ThuongHieu> ThuongHieus { get; set; }

    public virtual DbSet<VaiTro> VaiTros { get; set; }

    public virtual DbSet<YeuCauHoTro> YeuCauHoTros { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=QL_LinhKienMayTinh;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CauHinhPc>(entity =>
        {
            entity.HasKey(e => e.MaCauHinh).HasName("PK__CAU_HINH__8D813191C0DCA0EA");

            entity.ToTable("CAU_HINH_PC");

            entity.Property(e => e.MaCauHinh).HasColumnName("ma_cau_hinh");
            entity.Property(e => e.MaNguoiDung).HasColumnName("ma_nguoi_dung");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.TenCauHinh)
                .HasMaxLength(150)
                .HasColumnName("ten_cau_hinh");
            entity.Property(e => e.TongGiaDuKien)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("tong_gia_du_kien");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.CauHinhPcs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK_CauHinh_NguoiDung");
        });

        modelBuilder.Entity<ChiTietCauHinh>(entity =>
        {
            entity.HasKey(e => new { e.MaCauHinh, e.MaSanPham }).HasName("PK__CHI_TIET__545368014B14703B");

            entity.ToTable("CHI_TIET_CAU_HINH");

            entity.Property(e => e.MaCauHinh).HasColumnName("ma_cau_hinh");
            entity.Property(e => e.MaSanPham).HasColumnName("ma_san_pham");
            entity.Property(e => e.SoLuong)
                .HasDefaultValue(1)
                .HasColumnName("so_luong");

            entity.HasOne(d => d.MaCauHinhNavigation).WithMany(p => p.ChiTietCauHinhs)
                .HasForeignKey(d => d.MaCauHinh)
                .HasConstraintName("FK_CTCH_CauHinh");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ChiTietCauHinhs)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTCH_SanPham");
        });

        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => new { e.MaDonHang, e.MaSanPham }).HasName("PK__CHI_TIET__DB949C7A2E63EDAC");

            entity.ToTable("CHI_TIET_DON_HANG");

            entity.Property(e => e.MaDonHang).HasColumnName("ma_don_hang");
            entity.Property(e => e.MaSanPham).HasColumnName("ma_san_pham");
            entity.Property(e => e.DonGia)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("don_gia");
            entity.Property(e => e.NgayHetHanBh).HasColumnName("ngay_het_han_bh");
            entity.Property(e => e.SoLuong).HasColumnName("so_luong");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK_CTDH_DonHang");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CTDH_SanPham");
        });

        modelBuilder.Entity<DanhGia>(entity =>
        {
            entity.HasKey(e => e.MaDanhGia).HasName("PK__DANH_GIA__75DAD655ED71B932");

            entity.ToTable("DANH_GIA");

            entity.Property(e => e.MaDanhGia).HasColumnName("ma_danh_gia");
            entity.Property(e => e.BinhLuan).HasColumnName("binh_luan");
            entity.Property(e => e.MaNguoiDung).HasColumnName("ma_nguoi_dung");
            entity.Property(e => e.MaSanPham).HasColumnName("ma_san_pham");
            entity.Property(e => e.NgayDanhGia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_danh_gia");
            entity.Property(e => e.SoSao).HasColumnName("so_sao");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.MaNguoiDung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DanhGia_NguoiDung");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DanhGia_SanPham");
        });

        modelBuilder.Entity<DanhMuc>(entity =>
        {
            entity.HasKey(e => e.MaDanhMuc).HasName("PK__DANH_MUC__70624BDD560B8906");

            entity.ToTable("DANH_MUC");

            entity.HasIndex(e => e.TenDanhMuc, "UQ__DANH_MUC__B3D2892501451067").IsUnique();

            entity.Property(e => e.MaDanhMuc).HasColumnName("ma_danh_muc");
            entity.Property(e => e.MoTa).HasColumnName("mo_ta");
            entity.Property(e => e.TenDanhMuc)
                .HasMaxLength(100)
                .HasColumnName("ten_danh_muc");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.MaDonHang).HasName("PK__DON_HANG__0246C5EA07615B1A");

            entity.ToTable("DON_HANG");

            entity.Property(e => e.MaDonHang).HasColumnName("ma_don_hang");
            entity.Property(e => e.DiaChiGiao)
                .HasMaxLength(255)
                .HasColumnName("dia_chi_giao");
            entity.Property(e => e.MaNguoiDung).HasColumnName("ma_nguoi_dung");
            entity.Property(e => e.NgayDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_dat");
            entity.Property(e => e.PhiVanChuyen)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("phi_van_chuyen");
            entity.Property(e => e.PhuongThucTt)
                .HasMaxLength(50)
                .HasColumnName("phuong_thuc_tt");
            entity.Property(e => e.SdtNguoiNhan)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("sdt_nguoi_nhan");
            entity.Property(e => e.TongTien)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("tong_tien");
            entity.Property(e => e.TrangThaiTt)
                .HasMaxLength(50)
                .HasDefaultValue("Chưa thanh toán")
                .HasColumnName("trang_thai_tt");
            entity.Property(e => e.TrangThaiVc)
                .HasMaxLength(50)
                .HasDefaultValue("Chờ xác nhận")
                .HasColumnName("trang_thai_vc");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DonHang_NguoiDung");
        });

        modelBuilder.Entity<GioHang>(entity =>
        {
            entity.HasKey(e => new { e.MaNguoiDung, e.MaSanPham }).HasName("PK__GIO_HANG__C0117567CEE6E5E2");

            entity.ToTable("GIO_HANG");

            entity.Property(e => e.MaNguoiDung).HasColumnName("ma_nguoi_dung");
            entity.Property(e => e.MaSanPham).HasColumnName("ma_san_pham");
            entity.Property(e => e.NgayThem)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_them");
            entity.Property(e => e.SoLuong).HasColumnName("so_luong");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK_GioHang_NguoiDung");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.GioHangs)
                .HasForeignKey(d => d.MaSanPham)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GioHang_SanPham");
        });

        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.MaNguoiDung).HasName("PK__NGUOI_DU__19C32CF73FB85D7D");

            entity.ToTable("NGUOI_DUNG");

            entity.HasIndex(e => e.Email, "UQ__NGUOI_DU__AB6E6164E3C6A77B").IsUnique();

            entity.Property(e => e.MaNguoiDung).HasColumnName("ma_nguoi_dung");
            entity.Property(e => e.DiaChi)
                .HasMaxLength(255)
                .HasColumnName("dia_chi");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.GioiTinh)
                .HasMaxLength(10)
                .HasColumnName("gioi_tinh");
            entity.Property(e => e.HoTen)
                .HasMaxLength(100)
                .HasColumnName("ho_ten");
            entity.Property(e => e.MaVaiTro).HasColumnName("ma_vai_tro");
            entity.Property(e => e.MatKhau)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("mat_khau");
            entity.Property(e => e.NgaySinh).HasColumnName("ngay_sinh");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_tao");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("so_dien_thoai");
            entity.Property(e => e.TrangThai)
                .HasDefaultValue((byte)1)
                .HasColumnName("trang_thai");

            entity.HasOne(d => d.MaVaiTroNavigation).WithMany(p => p.NguoiDungs)
                .HasForeignKey(d => d.MaVaiTro)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NguoiDung_VaiTro");
        });

        modelBuilder.Entity<NhaCungCap>(entity =>
        {
            entity.HasKey(e => e.MaNcc).HasName("PK__NHA_CUNG__04FFEEB95666ABDF");

            entity.ToTable("NHA_CUNG_CAP");

            entity.Property(e => e.MaNcc).HasColumnName("ma_ncc");
            entity.Property(e => e.DiaChi)
                .HasMaxLength(255)
                .HasColumnName("dia_chi");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("so_dien_thoai");
            entity.Property(e => e.TenNcc)
                .HasMaxLength(150)
                .HasColumnName("ten_ncc");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham).HasName("PK__SAN_PHAM__9D25990CFAE345D7");

            entity.ToTable("SAN_PHAM");

            entity.Property(e => e.MaSanPham).HasColumnName("ma_san_pham");
            entity.Property(e => e.GiaBan)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("gia_ban");
            entity.Property(e => e.HinhAnh)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("hinh_anh");
            entity.Property(e => e.MaDanhMuc).HasColumnName("ma_danh_muc");
            entity.Property(e => e.MaNcc).HasColumnName("ma_ncc");
            entity.Property(e => e.MaThuongHieu).HasColumnName("ma_thuong_hieu");
            entity.Property(e => e.MoTa).HasColumnName("mo_ta");
            entity.Property(e => e.SoLuongTon).HasColumnName("so_luong_ton");
            entity.Property(e => e.TenSanPham)
                .HasMaxLength(200)
                .HasColumnName("ten_san_pham");
            entity.Property(e => e.ThoiGianBaoHanh)
                .HasDefaultValue(12)
                .HasColumnName("thoi_gian_bao_hanh");
            entity.Property(e => e.TrangThai)
                .HasDefaultValue((byte)1)
                .HasColumnName("trang_thai");

            entity.HasOne(d => d.MaDanhMucNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaDanhMuc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SanPham_DanhMuc");

            entity.HasOne(d => d.MaNccNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaNcc)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SanPham_NCC");

            entity.HasOne(d => d.MaThuongHieuNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaThuongHieu)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SanPham_ThuongHieu");
        });

        modelBuilder.Entity<ThongSoKyThuat>(entity =>
        {
            entity.HasKey(e => e.MaThongSo).HasName("PK__THONG_SO__E742DB418033BE43");

            entity.ToTable("THONG_SO_KY_THUAT");

            entity.Property(e => e.MaThongSo).HasColumnName("ma_thong_so");
            entity.Property(e => e.GiaTri)
                .HasMaxLength(100)
                .HasColumnName("gia_tri");
            entity.Property(e => e.MaSanPham).HasColumnName("ma_san_pham");
            entity.Property(e => e.TenThongSo)
                .HasMaxLength(100)
                .HasColumnName("ten_thong_so");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ThongSoKyThuats)
                .HasForeignKey(d => d.MaSanPham)
                .HasConstraintName("FK_ThongSo_SanPham");
        });

        modelBuilder.Entity<ThuongHieu>(entity =>
        {
            entity.HasKey(e => e.MaThuongHieu).HasName("PK__THUONG_H__C4FB3F328505F525");

            entity.ToTable("THUONG_HIEU");

            entity.HasIndex(e => e.TenThuongHieu, "UQ__THUONG_H__2A54B3504B094E2D").IsUnique();

            entity.Property(e => e.MaThuongHieu).HasColumnName("ma_thuong_hieu");
            entity.Property(e => e.QuocGia)
                .HasMaxLength(50)
                .HasColumnName("quoc_gia");
            entity.Property(e => e.TenThuongHieu)
                .HasMaxLength(100)
                .HasColumnName("ten_thuong_hieu");
        });

        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.HasKey(e => e.MaVaiTro).HasName("PK__VAI_TRO__4AE1754D22B6805A");

            entity.ToTable("VAI_TRO");

            entity.HasIndex(e => e.TenVaiTro, "UQ__VAI_TRO__E59C937C360C82BF").IsUnique();

            entity.Property(e => e.MaVaiTro).HasColumnName("ma_vai_tro");
            entity.Property(e => e.TenVaiTro)
                .HasMaxLength(50)
                .HasColumnName("ten_vai_tro");
        });

        modelBuilder.Entity<YeuCauHoTro>(entity =>
        {
            entity.HasKey(e => e.MaYeuCau).HasName("PK__YEU_CAU___CAD816D252CB2DD4");

            entity.ToTable("YEU_CAU_HO_TRO");

            entity.Property(e => e.MaYeuCau).HasColumnName("ma_yeu_cau");
            entity.Property(e => e.LoaiYeuCau)
                .HasMaxLength(50)
                .HasColumnName("loai_yeu_cau");
            entity.Property(e => e.MaDonHang).HasColumnName("ma_don_hang");
            entity.Property(e => e.MaNguoiDung).HasColumnName("ma_nguoi_dung");
            entity.Property(e => e.NgayGui)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("ngay_gui");
            entity.Property(e => e.NoiDung).HasColumnName("noi_dung");
            entity.Property(e => e.TrangThaiXuLy)
                .HasMaxLength(50)
                .HasDefaultValue("Chờ xử lý")
                .HasColumnName("trang_thai_xu_ly");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.YeuCauHoTros)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK_HoTro_DonHang");

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.YeuCauHoTros)
                .HasForeignKey(d => d.MaNguoiDung)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HoTro_NguoiDung");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
