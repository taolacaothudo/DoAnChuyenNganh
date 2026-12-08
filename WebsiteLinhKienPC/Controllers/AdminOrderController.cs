using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminOrderController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;

        public AdminOrderController(QlLinhKienMayTinhContext context)
        {
            _context = context;
        }

        // 1. DANH SÁCH ĐƠN HÀNG & BỘ LỌC
        public async Task<IActionResult> Index(string? trangThaiVc, string? trangThaiTt)
        {
            var query = _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation)
                .Include(d => d.ChiTietDonHangs)
                .AsQueryable();

            if (!string.IsNullOrEmpty(trangThaiVc))
                query = query.Where(d => d.TrangThaiVc == trangThaiVc);

            if (!string.IsNullOrEmpty(trangThaiTt))
                query = query.Where(d => d.TrangThaiTt == trangThaiTt);

            var orders = await query.OrderByDescending(d => d.NgayDat).ToListAsync();

            // Đếm nhanh các chỉ số để Admin dễ theo dõi
            var allOrders = await _context.DonHangs.ToListAsync();
            ViewBag.ChoXacNhanTt = allOrders.Count(d => d.TrangThaiTt == "Chờ xác nhận thanh toán");
            ViewBag.ChoXacNhanDon = allOrders.Count(d => d.TrangThaiVc == "Chờ xác nhận");
            ViewBag.TrangThaiVc = trangThaiVc;
            ViewBag.TrangThaiTt = trangThaiTt;

            return View(orders);
        }

        // 2. XEM CHI TIẾT ĐƠN HÀNG
        public async Task<IActionResult> Details(int id)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.MaNguoiDungNavigation)
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (donHang == null) return NotFound();
            return View(donHang);
        }

        // 3. NÚT DUYỆT NHANH "XÁC NHẬN ĐÃ NHẬN TIỀN CHUYỂN KHOẢN"
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmPaymentReceived(int id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return NotFound();

            donHang.TrangThaiTt = "Đã thanh toán";
            if (donHang.TrangThaiVc == "Chờ xác nhận")
            {
                donHang.TrangThaiVc = "Đã xác nhận";
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xác nhận thanh toán cho đơn hàng #{donHang.MaDonHang}!";
            return RedirectToAction(nameof(Details), new { id });
        }

        // 4. CẬP NHẬT TRẠNG THÁI THANH TOÁN & VẬN CHUYỂN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string trangThaiTt, string trangThaiVc)
        {
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (donHang == null) return NotFound();

            // Nếu Admin chuyển đơn từ trạng thái chưa hủy sang "Đã hủy" -> tự động hoàn tồn kho
            if (donHang.TrangThaiVc != "Đã hủy" && trangThaiVc == "Đã hủy")
            {
                foreach (var ct in donHang.ChiTietDonHangs)
                {
                    var sp = await _context.SanPhams.FindAsync(ct.MaSanPham);
                    if (sp != null) sp.SoLuongTon += ct.SoLuong;
                }
            }

            donHang.TrangThaiTt = trangThaiTt;
            donHang.TrangThaiVc = trangThaiVc;

            // Nếu giao hàng hoàn thành (đặc biệt đơn COD) mà quên đổi thanh toán -> tự động cập nhật
            if (trangThaiVc == "Hoàn thành" && donHang.TrangThaiTt == "Chưa thanh toán")
            {
                donHang.TrangThaiTt = "Đã thanh toán";
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Cập nhật trạng thái đơn hàng #{donHang.MaDonHang} thành công!";
            return RedirectToAction(nameof(Details), new { id });
        }

        // 5. BÁO CÁO THỐNG KÊ DOANH THU & TOP SẢN PHẨM BÁN CHẠY
        public async Task<IActionResult> Report(int? thang, int? nam)
        {
            int selectedYear = nam ?? DateTime.Now.Year;
            ViewBag.SelectedMonth = thang;
            ViewBag.SelectedYear = selectedYear;

            // Chỉ tính doanh thu các đơn không bị hủy và đã thanh toán hoặc hoàn thành
            var query = _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.MaSanPhamNavigation)
                .Where(d => d.NgayDat.Year == selectedYear && d.TrangThaiVc != "Đã hủy");

            if (thang.HasValue)
            {
                query = query.Where(d => d.NgayDat.Month == thang.Value);
            }

            var orders = await query.ToListAsync();
            var validRevenueOrders = orders
                .Where(d => d.TrangThaiTt == "Đã thanh toán" || d.TrangThaiVc == "Hoàn thành")
                .ToList();

            ViewBag.TongDoanhThu = validRevenueOrders.Sum(d => d.TongTien);
            ViewBag.TongSoDon = orders.Count;
            ViewBag.DonHoanThanh = orders.Count(d => d.TrangThaiVc == "Hoàn thành");
            ViewBag.TongSanPhamBanRa = validRevenueOrders
                .SelectMany(d => d.ChiTietDonHangs)
                .Sum(ct => ct.SoLuong);

            // Top 5 sản phẩm bán chạy nhất
            var topProducts = validRevenueOrders
                .SelectMany(d => d.ChiTietDonHangs)
                .GroupBy(ct => new
                {
                    ct.MaSanPham,
                    TenSanPham = ct.MaSanPhamNavigation?.TenSanPham ?? $"SP #{ct.MaSanPham}"
                })
                .Select(g => new TopProductStat
                {
                    TenSanPham = g.Key.TenSanPham,
                    SoLuongBan = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                })
                .OrderByDescending(x => x.SoLuongBan)
                .Take(5)
                .ToList();

            ViewBag.TopProducts = topProducts;
            return View(validRevenueOrders);
        }
    }

    // Class phụ hiển thị Top sản phẩm bán chạy
    public class TopProductStat
    {
        public string TenSanPham { get; set; } = string.Empty;
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }
}