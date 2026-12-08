using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    [Authorize]
    public class SupportController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;

        public SupportController(QlLinhKienMayTinhContext context)
        {
            _context = context;
        }

        // TRANG GỬI YÊU CẦU & XEM LỊCH SỬ HỖ TRỢ CỦA KHÁCH
        public async Task<IActionResult> Index()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            ViewBag.MyOrders = await _context.DonHangs
                .Where(d => d.MaNguoiDung == userId)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            var requests = await _context.Set<YeuCauHoTro>()
                .Where(y => y.MaNguoiDung == userId)
                .OrderByDescending(y => y.NgayGui)
                .ToListAsync();

            return View(requests);
        }

        // GỬI YÊU CẦU HỖ TRỢ / BẢO HÀNH MỚI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string loaiYeuCau, int? maDonHang, string noiDung)
        {
            if (string.IsNullOrWhiteSpace(noiDung))
            {
                TempData["Error"] = "Vui lòng nhập nội dung cần hỗ trợ.";
                return RedirectToAction(nameof(Index));
            }

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var yeuCau = new YeuCauHoTro
            {
                MaNguoiDung = userId,
                MaDonHang = maDonHang,
                LoaiYeuCau = loaiYeuCau,
                NoiDung = noiDung.Trim(),
                TrangThaiXuLy = "Chờ xử lý",
                NgayGui = DateTime.Now
            };

            _context.Set<YeuCauHoTro>().Add(yeuCau);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã gửi yêu cầu hỗ trợ thành công! Nhân viên sẽ sớm phản hồi cho bạn.";
            return RedirectToAction(nameof(Index));
        }
    }
}