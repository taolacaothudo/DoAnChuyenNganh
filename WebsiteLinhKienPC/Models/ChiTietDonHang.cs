using System;
using System.Collections.Generic;

namespace WebsiteLinhKienPC.Models;

public partial class ChiTietDonHang
{
    public int MaDonHang { get; set; }

    public int MaSanPham { get; set; }

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public DateOnly? NgayHetHanBh { get; set; }

    public virtual DonHang MaDonHangNavigation { get; set; } = null!;

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
