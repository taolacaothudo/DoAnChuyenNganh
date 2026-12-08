using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;

        public AdminUserController(QlLinhKienMayTinhContext context)
        {
            _context = context;
        }

        // 1. DANH SÁCH TÀI KHOẢN
        public async Task<IActionResult> Index(string? tuKhoa, int? maVaiTro)
        {
            var query = _context.NguoiDungs
                .Include(u => u.MaVaiTroNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string kw = tuKhoa.Trim();
                query = query.Where(u => u.HoTen.Contains(kw) || u.Email.Contains(kw) || (u.SoDienThoai != null && u.SoDienThoai.Contains(kw)));
            }

            if (maVaiTro.HasValue)
            {
                query = query.Where(u => u.MaVaiTro == maVaiTro.Value);
            }

            ViewBag.VaiTros = await _context.Set<VaiTro>().ToListAsync();
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.MaVaiTro = maVaiTro;
            ViewBag.CurrentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var users = await query.OrderByDescending(u => u.NgayTao).ToListAsync();
            return View(users);
        }

        // 2. CẬP NHẬT VAI TRÒ (PHÂN QUYỀN)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRole(int maNguoiDung, int maVaiTro)
        {
            int currentAdminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (maNguoiDung == currentAdminId)
            {
                TempData["Error"] = "Bạn không thể tự thay đổi vai trò của chính mình.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _context.NguoiDungs.FindAsync(maNguoiDung);
            if (user == null) return NotFound();

            user.MaVaiTro = maVaiTro;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật phân quyền cho tài khoản {user.Email}.";
            return RedirectToAction(nameof(Index));
        }

        // 3. KHÓA / MỞ KHÓA TÀI KHOẢN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int maNguoiDung)
        {
            int currentAdminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            if (maNguoiDung == currentAdminId)
            {
                TempData["Error"] = "Bạn không thể tự khóa tài khoản đang đăng nhập.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _context.NguoiDungs.FindAsync(maNguoiDung);
            if (user == null) return NotFound();

            user.TrangThai = user.TrangThai == 1 ? (byte)0 : (byte)1;
            await _context.SaveChangesAsync();

            TempData["Success"] = user.TrangThai == 1
                ? $"Đã mở khóa tài khoản {user.Email}."
                : $"Đã khóa tài khoản {user.Email}.";

            return RedirectToAction(nameof(Index));
        }
    }
}