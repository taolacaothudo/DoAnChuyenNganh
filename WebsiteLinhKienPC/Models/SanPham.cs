using System;
using System.Collections.Generic;

namespace WebsiteLinhKienPC.Models;

public partial class SanPham
{
    public int MaSanPham { get; set; }

    public int MaDanhMuc { get; set; }

    public int MaThuongHieu { get; set; }

    public int MaNcc { get; set; }

    public string TenSanPham { get; set; } = null!;

    public decimal GiaBan { get; set; }

    public int SoLuongTon { get; set; }

    public int ThoiGianBaoHanh { get; set; }

    public string? HinhAnh { get; set; }

    public string? MoTa { get; set; }

    public byte TrangThai { get; set; }

    public virtual ICollection<ChiTietCauHinh> ChiTietCauHinhs { get; set; } = new List<ChiTietCauHinh>();

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<DanhGia> DanhGia { get; set; } = new List<DanhGia>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual DanhMuc MaDanhMucNavigation { get; set; } = null!;

    public virtual NhaCungCap MaNccNavigation { get; set; } = null!;

    public virtual ThuongHieu MaThuongHieuNavigation { get; set; } = null!;

    public virtual ICollection<ThongSoKyThuat> ThongSoKyThuats { get; set; } = new List<ThongSoKyThuat>();
}
