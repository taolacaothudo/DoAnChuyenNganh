using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCatalogController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;

        public AdminCatalogController(QlLinhKienMayTinhContext context)
        {
            _context = context;
        }

        // Hiển thị cả 3 bảng trên cùng 1 trang
        public async Task<IActionResult> Index(string tab = "danhmuc")
        {
            ViewBag.ActiveTab = tab;
            ViewBag.DanhMucs = await _context.DanhMucs.OrderByDescending(x => x.MaDanhMuc).ToListAsync();
            ViewBag.ThuongHieus = await _context.ThuongHieus.OrderByDescending(x => x.MaThuongHieu).ToListAsync();
            ViewBag.NhaCungCaps = await _context.NhaCungCaps.OrderByDescending(x => x.MaNcc).ToListAsync();
            return View();
        }

        // ================= 1. DANH MỤC =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(string tenDanhMuc, string? moTa)
        {
            if (string.IsNullOrWhiteSpace(tenDanhMuc))
            {
                TempData["Error"] = "Tên danh mục không được để trống.";
                return RedirectToAction(nameof(Index), new { tab = "danhmuc" });
            }

            bool exists = await _context.DanhMucs.AnyAsync(x => x.TenDanhMuc == tenDanhMuc.Trim());
            if (exists)
            {
                TempData["Error"] = "Danh mục này đã tồn tại.";
                return RedirectToAction(nameof(Index), new { tab = "danhmuc" });
            }

            _context.DanhMucs.Add(new DanhMuc { TenDanhMuc = tenDanhMuc.Trim(), MoTa = moTa });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Thêm danh mục thành công!";
            return RedirectToAction(nameof(Index), new { tab = "danhmuc" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var item = await _context.DanhMucs.FindAsync(id);
            if (item != null)
            {
                try
                {
                    _context.DanhMucs.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã xóa danh mục.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "Không thể xóa vì đang có sản phẩm thuộc danh mục này.";
                }
            }
            return RedirectToAction(nameof(Index), new { tab = "danhmuc" });
        }

        // ================= 2. THƯƠNG HIỆU =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBrand(string tenThuongHieu, string? quocGia)
        {
            if (string.IsNullOrWhiteSpace(tenThuongHieu))
            {
                TempData["Error"] = "Tên thương hiệu không được để trống.";
                return RedirectToAction(nameof(Index), new { tab = "thuonghieu" });
            }

            bool exists = await _context.ThuongHieus.AnyAsync(x => x.TenThuongHieu == tenThuongHieu.Trim());
            if (exists)
            {
                TempData["Error"] = "Thương hiệu này đã tồn tại.";
                return RedirectToAction(nameof(Index), new { tab = "thuonghieu" });
            }

            _context.ThuongHieus.Add(new ThuongHieu { TenThuongHieu = tenThuongHieu.Trim(), QuocGia = quocGia });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Thêm thương hiệu mới thành công!";
            return RedirectToAction(nameof(Index), new { tab = "thuonghieu" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBrand(int id)
        {
            var item = await _context.ThuongHieus.FindAsync(id);
            if (item != null)
            {
                try
                {
                    _context.ThuongHieus.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã xóa thương hiệu.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "Không thể xóa vì đang có sản phẩm thuộc thương hiệu này.";
                }
            }
            return RedirectToAction(nameof(Index), new { tab = "thuonghieu" });
        }

        // ================= 3. NHÀ CUNG CẤP =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSupplier(string tenNcc, string? soDienThoai, string? email, string? diaChi)
        {
            if (string.IsNullOrWhiteSpace(tenNcc))
            {
                TempData["Error"] = "Tên nhà cung cấp không được để trống.";
                return RedirectToAction(nameof(Index), new { tab = "ncc" });
            }

            _context.NhaCungCaps.Add(new NhaCungCap
            {
                TenNcc = tenNcc.Trim(),
                SoDienThoai = soDienThoai,
                Email = email,
                DiaChi = diaChi
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = "Thêm nhà cung cấp mới thành công!";
            return RedirectToAction(nameof(Index), new { tab = "ncc" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var item = await _context.NhaCungCaps.FindAsync(id);
            if (item != null)
            {
                try
                {
                    _context.NhaCungCaps.Remove(item);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã xóa nhà cung cấp.";
                }
                catch (DbUpdateException)
                {
                    TempData["Error"] = "Không thể xóa vì đang có sản phẩm do nhà cung cấp này phân phối.";
                }
            }
            return RedirectToAction(nameof(Index), new { tab = "ncc" });
        }
    }
}