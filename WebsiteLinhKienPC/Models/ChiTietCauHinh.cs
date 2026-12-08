using System;
using System.Collections.Generic;

namespace WebsiteLinhKienPC.Models;

public partial class ChiTietCauHinh
{
    public int MaCauHinh { get; set; }

    public int MaSanPham { get; set; }

    public int SoLuong { get; set; }

    public virtual CauHinhPc MaCauHinhNavigation { get; set; } = null!;

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
