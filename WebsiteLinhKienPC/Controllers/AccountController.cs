using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    public class AccountController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;
        private readonly PasswordHasher<NguoiDung> _passwordHasher;

        public AccountController(QlLinhKienMayTinhContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<NguoiDung>();
        }

        // --- ĐĂNG KÝ ---
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string hoTen, string email, string matKhau, string soDienThoai, string diaChi)
        {
            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(matKhau))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Họ tên, Email và Mật khẩu.";
                return View();
            }

            // Kiểm tra trùng Email
            bool emailExists = await _context.NguoiDungs.AnyAsync(u => u.Email == email);
            if (emailExists)
            {
                ViewBag.Error = "Email này đã được đăng ký. Vui lòng dùng email khác.";
                return View();
            }

            // Tìm mã vai trò "Khách hàng" tự động
            var vaiTroKhach = await _context.VaiTros.FirstOrDefaultAsync(v => v.TenVaiTro == "Khách hàng");
            if (vaiTroKhach == null)
            {
                ViewBag.Error = "Lỗi hệ thống: Chưa có vai trò Khách hàng trong CSDL.";
                return View();
            }

            var nguoiDung = new NguoiDung
            {
                HoTen = hoTen,
                Email = email,
                SoDienThoai = soDienThoai,
                DiaChi = diaChi,
                MaVaiTro = vaiTroKhach.MaVaiTro,
                TrangThai = 1,
                NgayTao = DateTime.Now
            };

            // Mã hóa mật khẩu trước khi lưu
            nguoiDung.MatKhau = _passwordHasher.HashPassword(nguoiDung, matKhau);

            _context.NguoiDungs.Add(nguoiDung);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        // --- ĐĂNG NHẬP ---
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string matKhau)
        {
            var user = await _context.NguoiDungs
                .Include(u => u.MaVaiTroNavigation)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                ViewBag.Error = "Email hoặc mật khẩu không chính xác.";
                return View();
            }

            if (user.TrangThai == 0)
            {
                ViewBag.Error = "Tài khoản của bạn đã bị khóa.";
                return View();
            }

            // Kiểm tra mật khẩu đã mã hóa
            var result = _passwordHasher.VerifyHashedPassword(user, user.MatKhau, matKhau);
            if (result == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Email hoặc mật khẩu không chính xác.";
                return View();
            }

            // Lưu thông tin định danh & phân quyền vào Cookie
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()),
                new Claim(ClaimTypes.Name, user.HoTen),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.MaVaiTroNavigation.TenVaiTro)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }

        // --- ĐĂNG XUẤT ---
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // --- BÁO LỖI KHÔNG ĐỦ QUYỀN ---
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}