using System;
using System.Collections.Generic;

namespace WebsiteLinhKienPC.Models;

public partial class NguoiDung
{
    public int MaNguoiDung { get; set; }

    public int MaVaiTro { get; set; }

    public string HoTen { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public string? SoDienThoai { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public string? GioiTinh { get; set; }

    public string? DiaChi { get; set; }

    public byte TrangThai { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual ICollection<CauHinhPc> CauHinhPcs { get; set; } = new List<CauHinhPc>();

    public virtual ICollection<DanhGia> DanhGia { get; set; } = new List<DanhGia>();

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

    public virtual ICollection<GioHang> GioHangs { get; set; } = new List<GioHang>();

    public virtual VaiTro MaVaiTroNavigation { get; set; } = null!;

    public virtual ICollection<YeuCauHoTro> YeuCauHoTros { get; set; } = new List<YeuCauHoTro>();
}
