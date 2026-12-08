using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    [Authorize(Roles = "Admin")] // Chỉ tài khoản Admin mới được truy cập
    public class AdminProductController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminProductController(QlLinhKienMayTinhContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 1. DANH SÁCH SẢN PHẨM
        public async Task<IActionResult> Index()
        {
            var sanPhams = await _context.SanPhams
                .Include(s => s.MaDanhMucNavigation)
                .Include(s => s.MaThuongHieuNavigation)
                .Include(s => s.MaNccNavigation)
                .OrderByDescending(s => s.MaSanPham)
                .ToListAsync();

            return View(sanPhams);
        }

        // 2. THÊM SẢN PHẨM (GET)
        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        // 2. THÊM SẢN PHẨM (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SanPham sanPham, IFormFile? hinhAnhFile)
        {
            // Bỏ qua kiểm tra các thuộc tính liên kết (Navigation Properties)
            ModelState.Remove("MaDanhMucNavigation");
            ModelState.Remove("MaThuongHieuNavigation");
            ModelState.Remove("MaNccNavigation");

            if (ModelState.IsValid)
            {
                if (hinhAnhFile != null && hinhAnhFile.Length > 0)
                {
                    sanPham.HinhAnh = await SaveImageAsync(hinhAnhFile);
                }

                sanPham.TrangThai = 1;
                _context.SanPhams.Add(sanPham);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm linh kiện mới thành công!";
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(sanPham);
            return View(sanPham);
        }

        // 3. SỬA SẢN PHẨM (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            LoadDropdowns(sanPham);
            return View(sanPham);
        }

        // 3. SỬA SẢN PHẨM (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SanPham sanPham, IFormFile? hinhAnhFile)
        {
            if (id != sanPham.MaSanPham) return NotFound();

            ModelState.Remove("MaDanhMucNavigation");
            ModelState.Remove("MaThuongHieuNavigation");
            ModelState.Remove("MaNccNavigation");

            if (ModelState.IsValid)
            {
                var existingProduct = await _context.SanPhams.FindAsync(id);
                if (existingProduct == null) return NotFound();

                existingProduct.TenSanPham = sanPham.TenSanPham;
                existingProduct.MaDanhMuc = sanPham.MaDanhMuc;
                existingProduct.MaThuongHieu = sanPham.MaThuongHieu;
                existingProduct.MaNcc = sanPham.MaNcc;
                existingProduct.GiaBan = sanPham.GiaBan;
                existingProduct.SoLuongTon = sanPham.SoLuongTon;
                existingProduct.ThoiGianBaoHanh = sanPham.ThoiGianBaoHanh;
                existingProduct.MoTa = sanPham.MoTa;
                existingProduct.TrangThai = sanPham.TrangThai;

                // Nếu Admin chọn ảnh mới thì lưu đè tên file mới
                if (hinhAnhFile != null && hinhAnhFile.Length > 0)
                {
                    existingProduct.HinhAnh = await SaveImageAsync(hinhAnhFile);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Cập nhật thông tin linh kiện thành công!";
                return RedirectToAction(nameof(Index));
            }

            LoadDropdowns(sanPham);
            return View(sanPham);
        }

        // 4. XÓA SẢN PHẨM (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            try
            {
                _context.SanPhams.Remove(sanPham);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa linh kiện khỏi hệ thống.";
            }
            catch (DbUpdateException)
            {
                // Nếu sản phẩm đã có trong đơn hàng hoặc cấu hình PC, chuyển sang Ngừng bán thay vì xóa cứng
                sanPham.TrangThai = 0;
                await _context.SaveChangesAsync();
                TempData["Error"] = "Sản phẩm đã phát sinh dữ liệu liên quan nên hệ thống tự chuyển sang trạng thái 'Ngừng bán'.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Hàm phụ: Nạp dữ liệu cho các ô chọn (Dropdown)
        private void LoadDropdowns(SanPham? sp = null)
        {
            ViewBag.DanhMucs = new SelectList(_context.DanhMucs, "MaDanhMuc", "TenDanhMuc", sp?.MaDanhMuc);
            ViewBag.ThuongHieus = new SelectList(_context.ThuongHieus, "MaThuongHieu", "TenThuongHieu", sp?.MaThuongHieu);
            ViewBag.NhaCungCaps = new SelectList(_context.NhaCungCaps, "MaNcc", "TenNcc", sp?.MaNcc);
        }

        // Hàm phụ: Lưu file ảnh vào wwwroot/images/products
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            string uploadFolder = Path.Combine(_env.WebRootPath, "images", "products");
            Directory.CreateDirectory(uploadFolder);

            string uniqueFileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }
    }
}