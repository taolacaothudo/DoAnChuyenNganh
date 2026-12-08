using System;
using System.Collections.Generic;

namespace WebsiteLinhKienPC.Models;

public partial class YeuCauHoTro
{
    public int MaYeuCau { get; set; }

    public int MaNguoiDung { get; set; }

    public int? MaDonHang { get; set; }

    public string LoaiYeuCau { get; set; } = null!;

    public string NoiDung { get; set; } = null!;

    public string TrangThaiXuLy { get; set; } = null!;

    public DateTime NgayGui { get; set; }

    public virtual DonHang? MaDonHangNavigation { get; set; }

    public virtual NguoiDung MaNguoiDungNavigation { get; set; } = null!;
}
