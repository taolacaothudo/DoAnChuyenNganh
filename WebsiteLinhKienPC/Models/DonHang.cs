using System;
using System.Collections.Generic;

namespace WebsiteLinhKienPC.Models;

public partial class DonHang
{
    public int MaDonHang { get; set; }

    public int MaNguoiDung { get; set; }

    public DateTime NgayDat { get; set; }

    public decimal PhiVanChuyen { get; set; }

    public decimal TongTien { get; set; }

    public string DiaChiGiao { get; set; } = null!;

    public string SdtNguoiNhan { get; set; } = null!;

    public string PhuongThucTt { get; set; } = null!;

    public string TrangThaiTt { get; set; } = null!;

    public string TrangThaiVc { get; set; } = null!;

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual NguoiDung MaNguoiDungNavigation { get; set; } = null!;

    public virtual ICollection<YeuCauHoTro> YeuCauHoTros { get; set; } = new List<YeuCauHoTro>();
}
