using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminFeedbackController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;

        public AdminFeedbackController(QlLinhKienMayTinhContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string tab = "hotro")
        {
            ViewBag.ActiveTab = tab;

            ViewBag.YeuCaus = await _context.Set<YeuCauHoTro>()
                .Include(y => y.MaNguoiDungNavigation)
                .OrderByDescending(y => y.NgayGui)
                .ToListAsync();

            ViewBag.DanhGias = await _context.Set<DanhGia>()
                .Include(d => d.MaNguoiDungNavigation)
                .Include(d => d.MaSanPhamNavigation)
                .OrderByDescending(d => d.NgayDanhGia)
                .ToListAsync();

            return View();
        }

        // CẬP NHẬT TRẠNG THÁI YÊU CẦU HỖ TRỢ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSupportStatus(int maYeuCau, string trangThaiXuLy)
        {
            var yc = await _context.Set<YeuCauHoTro>().FindAsync(maYeuCau);
            if (yc != null)
            {
                yc.TrangThaiXuLy = trangThaiXuLy;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã cập nhật trạng thái yêu cầu #{maYeuCau} thành '{trangThaiXuLy}'.";
            }
            return RedirectToAction(nameof(Index), new { tab = "hotro" });
        }

        // XÓA ĐÁNH GIÁ SPAM / KHÔNG PHÙ HỢP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(int maDanhGia)
        {
            var dg = await _context.Set<DanhGia>().FindAsync(maDanhGia);
            if (dg != null)
            {
                _context.Set<DanhGia>().Remove(dg);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa đánh giá.";
            }
            return RedirectToAction(nameof(Index), new { tab = "danhgia" });
        }
    }
}