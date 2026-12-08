using System;
using System.Collections.Generic;

namespace WebsiteLinhKienPC.Models;

public partial class ThongSoKyThuat
{
    public int MaThongSo { get; set; }

    public int MaSanPham { get; set; }

    public string TenThongSo { get; set; } = null!;

    public string GiaTri { get; set; } = null!;

    public virtual SanPham MaSanPhamNavigation { get; set; } = null!;
}
