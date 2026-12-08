using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    public class HomeController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;

        public HomeController(QlLinhKienMayTinhContext context)
        {
            _context = context;
        }

        // TRANG CHỦ: HIỂN THỊ, TÌM KIẾM & LỌC SẢN PHẨM
        public async Task<IActionResult> Index(string? tuKhoa, int? maDanhMuc, int? maThuongHieu, string? sapXep)
        {
            // Chỉ lấy sản phẩm đang kinh doanh (TrangThai == 1)
            var query = _context.SanPhams
                .Include(s => s.MaDanhMucNavigation)
                .Include(s => s.MaThuongHieuNavigation)
                .Where(s => s.TrangThai == 1)
                .AsQueryable();

            // 1. Tìm kiếm theo từ khóa
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string kw = tuKhoa.Trim();
                query = query.Where(s => s.TenSanPham.Contains(kw) || (s.MoTa != null && s.MoTa.Contains(kw)));
            }

            // 2. Lọc theo Danh mục
            if (maDanhMuc.HasValue)
            {
                query = query.Where(s => s.MaDanhMuc == maDanhMuc.Value);
            }

            // 3. Lọc theo Thương hiệu
            if (maThuongHieu.HasValue)
            {
                query = query.Where(s => s.MaThuongHieu == maThuongHieu.Value);
            }

            // 4. Sắp xếp
            query = sapXep switch
            {
                "gia_tang" => query.OrderBy(s => s.GiaBan),
                "gia_giam" => query.OrderByDescending(s => s.GiaBan),
                _ => query.OrderByDescending(s => s.MaSanPham) // Mặc định: Mới nhất
            };

            // Truyền danh sách bộ lọc và giá trị đang chọn ra View
            ViewBag.DanhMucs = await _context.DanhMucs.ToListAsync();
            ViewBag.ThuongHieus = await _context.ThuongHieus.ToListAsync();
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.MaDanhMuc = maDanhMuc;
            ViewBag.MaThuongHieu = maThuongHieu;
            ViewBag.SapXep = sapXep;

            var danhSach = await query.ToListAsync();
            return View(danhSach);
        }

        // CHI TIẾT SẢN PHẨM & THÔNG SỐ KỸ THUẬT
        // CHI TIẾT SẢN PHẨM, THÔNG SỐ KỸ THUẬT & ĐÁNH GIÁ
        public async Task<IActionResult> Details(int id)
        {
            var sanPham = await _context.SanPhams
                .Include(s => s.MaDanhMucNavigation)
                .Include(s => s.MaThuongHieuNavigation)
                .Include(s => s.MaNccNavigation)
                .FirstOrDefaultAsync(s => s.MaSanPham == id);

            if (sanPham == null) return NotFound();

            ViewBag.ThongSos = await _context.ThongSoKyThuats
                .Where(t => t.MaSanPham == id)
                .ToListAsync();

            var danhGias = await _context.Set<DanhGia>()
                .Include(d => d.MaNguoiDungNavigation)
                .Where(d => d.MaSanPham == id)
                .OrderByDescending(d => d.NgayDanhGia)
                .ToListAsync();

            ViewBag.DanhGias = danhGias;
            ViewBag.DiemTrungBinh = danhGias.Any() ? Math.Round(danhGias.Average(d => d.SoSao), 1) : 0;

            return View(sanPham);
        }

        // KHÁCH HÀNG GỬI ĐÁNH GIÁ SẢN PHẨM
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int maSanPham, int soSao, string? binhLuan)
        {
            if (soSao < 1) soSao = 1;
            if (soSao > 5) soSao = 5;

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var danhGia = new DanhGia
            {
                MaNguoiDung = userId,
                MaSanPham = maSanPham,
                SoSao = soSao,
                BinhLuan = binhLuan?.Trim(),
                NgayDanhGia = DateTime.Now
            };

            _context.Set<DanhGia>().Add(danhGia);
            await _context.SaveChangesAsync();

            TempData["ReviewSuccess"] = "Cảm ơn bạn đã gửi đánh giá sản phẩm!";
            return RedirectToAction(nameof(Details), new { id = maSanPham });
        }
    }
}