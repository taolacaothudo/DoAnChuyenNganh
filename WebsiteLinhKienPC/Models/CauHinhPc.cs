using System;
using System.Collections.Generic;

namespace WebsiteLinhKienPC.Models;

public partial class CauHinhPc
{
    public int MaCauHinh { get; set; }

    public int? MaNguoiDung { get; set; }

    public string TenCauHinh { get; set; } = null!;

    public decimal TongGiaDuKien { get; set; }

    public DateTime NgayTao { get; set; }

    public virtual ICollection<ChiTietCauHinh> ChiTietCauHinhs { get; set; } = new List<ChiTietCauHinh>();

    public virtual NguoiDung? MaNguoiDungNavigation { get; set; }
}
