using System;
using System.Collections.Generic;

namespace WebsiteLinhKienPC.Models;

public partial class GioHang
{
    public int MaNguoiDung { get; set; }

    public int MaSanPham { get; set; }

    public int SoLuong { get; set; }

    public DateTime NgayThem { get; set; }

    public virtual NguoiDung MaNguoiDungNavigation { get; set; } = null!;

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
