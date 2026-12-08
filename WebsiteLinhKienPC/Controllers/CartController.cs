using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    public class CartController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;
        private const string CART_SESSION_KEY = "SHOPPING_CART";
        private const string BUILD_SESSION_KEY = "BUILD_PC_CONFIG";

        public CartController(QlLinhKienMayTinhContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CART_SESSION_KEY);
            if (string.IsNullOrEmpty(json)) return new List<CartItem>();
            return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(CART_SESSION_KEY, JsonSerializer.Serialize(cart));
        }

        // 1. XEM GIỎ HÀNG
        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // 2. THÊM 1 SẢN PHẨM VÀO GIỎ (từ trang Chi tiết)
        [HttpPost]
        public async Task<IActionResult> AddToCart(int maSanPham, int soLuong = 1)
        {
            if (soLuong < 1) soLuong = 1;

            var sp = await _context.SanPhams.FindAsync(maSanPham);
            if (sp == null || sp.TrangThai != 1 || sp.SoLuongTon <= 0)
            {
                TempData["Error"] = "Sản phẩm hiện không khả dụng hoặc đã hết hàng.";
                return RedirectToAction("Index", "Home");
            }

            var cart = GetCart();
            var existing = cart.FirstOrDefault(c => c.MaSanPham == maSanPham);

            if (existing != null)
            {
                existing.SoLuong = Math.Min(existing.SoLuong + soLuong, sp.SoLuongTon);
            }
            else
            {
                cart.Add(new CartItem
                {
                    MaSanPham = sp.MaSanPham,
                    TenSanPham = sp.TenSanPham,
                    HinhAnh = sp.HinhAnh,
                    GiaBan = sp.GiaBan,
                    SoLuong = Math.Min(soLuong, sp.SoLuongTon)
                });
            }

            SaveCart(cart);
            TempData["Success"] = $"Đã thêm \"{sp.TenSanPham}\" vào giỏ hàng.";
            return RedirectToAction(nameof(Index));
        }

        // 3. THÊM TOÀN BỘ CẤU HÌNH TỪ TRANG BUILD PC VÀO GIỎ
        [HttpPost]
        public async Task<IActionResult> AddBuildToCart()
        {
            var buildJson = HttpContext.Session.GetString(BUILD_SESSION_KEY);
            if (string.IsNullOrEmpty(buildJson))
            {
                TempData["Error"] = "Bạn chưa chọn linh kiện nào trong cấu hình Build PC.";
                return RedirectToAction("Index", "BuildPc");
            }

            var buildIds = JsonSerializer.Deserialize<Dictionary<int, int>>(buildJson);
            if (buildIds == null || !buildIds.Any())
                return RedirectToAction("Index", "BuildPc");

            var cart = GetCart();
            foreach (var maSanPham in buildIds.Values)
            {
                var sp = await _context.SanPhams.FindAsync(maSanPham);
                if (sp == null || sp.TrangThai != 1 || sp.SoLuongTon <= 0) continue;

                var existing = cart.FirstOrDefault(c => c.MaSanPham == maSanPham);
                if (existing != null)
                {
                    existing.SoLuong = Math.Min(existing.SoLuong + 1, sp.SoLuongTon);
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        MaSanPham = sp.MaSanPham,
                        TenSanPham = sp.TenSanPham,
                        HinhAnh = sp.HinhAnh,
                        GiaBan = sp.GiaBan,
                        SoLuong = 1
                    });
                }
            }

            SaveCart(cart);
            TempData["Success"] = "Đã chuyển toàn bộ cấu hình PC vào giỏ hàng!";
            return RedirectToAction(nameof(Index));
        }

        // 4. CẬP NHẬT SỐ LƯỢNG TRONG GIỎ
        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int maSanPham, int soLuong)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.MaSanPham == maSanPham);
            if (item != null)
            {
                if (soLuong <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    var sp = await _context.SanPhams.FindAsync(maSanPham);
                    int maxStock = sp?.SoLuongTon ?? 1;
                    if (soLuong > maxStock)
                    {
                        TempData["Error"] = $"Sản phẩm \"{item.TenSanPham}\" chỉ còn tối đa {maxStock} cái trong kho.";
                        item.SoLuong = maxStock;
                    }
                    else
                    {
                        item.SoLuong = soLuong;
                    }
                }
                SaveCart(cart);
            }
            return RedirectToAction(nameof(Index));
        }
        // CẬP NHẬT SỐ LƯỢNG TỰ ĐỘNG (KHÔNG TẢI LẠI TRANG)
        [HttpPost]
        public async Task<IActionResult> UpdateQuantityAjax(int maSanPham, int soLuong)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.MaSanPham == maSanPham);
            if (item == null)
                return Json(new { success = false });

            string? warning = null;
            if (soLuong < 1) soLuong = 1;

            var sp = await _context.SanPhams.FindAsync(maSanPham);
            int maxStock = sp?.SoLuongTon ?? 1;

            if (soLuong > maxStock)
            {
                soLuong = maxStock;
                warning = $"Sản phẩm \"{item.TenSanPham}\" chỉ còn tối đa {maxStock} cái trong kho.";
            }

            item.SoLuong = soLuong;
            SaveCart(cart);

            decimal tongTien = cart.Sum(x => x.ThanhTien);

            return Json(new
            {
                success = true,
                soLuong = item.SoLuong,
                thanhTien = item.ThanhTien.ToString("N0") + " đ",
                tongTien = tongTien.ToString("N0") + " đ",
                warning
            });
        }

        // 5. XÓA 1 MÓN KHỎI GIỎ
        [HttpPost]
        public IActionResult Remove(int maSanPham)
        {
            var cart = GetCart();
            cart.RemoveAll(c => c.MaSanPham == maSanPham);
            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        // 6. TRANG ĐẶT MUA HÀNG (Bắt buộc đăng nhập)
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction(nameof(Index));
            }

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var user = await _context.NguoiDungs.FindAsync(userId);

            decimal tamTinh = cart.Sum(c => c.ThanhTien);
            decimal phiShip = tamTinh >= 5000000 ? 0 : 30000; // Miễn phí ship cho đơn từ 5 triệu

            ViewBag.Cart = cart;
            ViewBag.TamTinh = tamTinh;
            ViewBag.PhiShip = phiShip;
            ViewBag.TongTien = tamTinh + phiShip;
            ViewBag.User = user;

            return View();
        }

        // 7. XỬ LÝ CHỐT ĐƠN HÀNG (Kiểm tra tồn kho + Trừ kho + Lưu DB)
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string diaChiGiao, string soDienThoai, string phuongThucThanhToan, string? ghiChu)
        {
            var cart = GetCart();
            if (!cart.Any()) return RedirectToAction(nameof(Index));

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Kiểm tra tồn kho lần cuối trước khi tạo đơn
            foreach (var item in cart)
            {
                var sp = await _context.SanPhams.FindAsync(item.MaSanPham);
                if (sp == null || sp.SoLuongTon < item.SoLuong)
                {
                    TempData["Error"] = $"Sản phẩm \"{item.TenSanPham}\" không đủ hàng (chỉ còn {sp?.SoLuongTon ?? 0}). Vui lòng cập nhật lại giỏ hàng.";
                    return RedirectToAction(nameof(Index));
                }
            }

            decimal tamTinh = cart.Sum(c => c.ThanhTien);
            decimal phiShip = tamTinh >= 5000000 ? 0 : 30000;

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Tạo Đơn hàng
                bool isBankTransfer = phuongThucThanhToan == "Chuyển khoản";

                var donHang = new DonHang
                {
                    MaNguoiDung = userId,
                    NgayDat = DateTime.Now,
                    PhiVanChuyen = phiShip,
                    TongTien = tamTinh + phiShip,
                    DiaChiGiao = diaChiGiao,
                    SdtNguoiNhan = soDienThoai,
                    PhuongThucTt = phuongThucThanhToan,
                    TrangThaiTt = isBankTransfer ? "Chờ thanh toán" : "Chưa thanh toán",
                    TrangThaiVc = "Chờ xác nhận"
                };

                _context.DonHangs.Add(donHang);
                await _context.SaveChangesAsync();

                // Tạo Chi tiết đơn hàng & Trừ số lượng tồn kho
                foreach (var item in cart)
                {
                    var sp = await _context.SanPhams.FindAsync(item.MaSanPham);
                    sp!.SoLuongTon -= item.SoLuong;

                    var chiTiet = new ChiTietDonHang
                    {
                        MaDonHang = donHang.MaDonHang,
                        MaSanPham = item.MaSanPham,
                        SoLuong = item.SoLuong,
                        DonGia = item.GiaBan
                    };
                    _context.ChiTietDonHangs.Add(chiTiet);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Xóa giỏ hàng sau khi đặt thành công
                // Xóa giỏ hàng sau khi tạo đơn
                HttpContext.Session.Remove(CART_SESSION_KEY);

                // Nếu chọn Chuyển khoản thì dẫn sang trang quét QR trước
                if (isBankTransfer)
                {
                    return RedirectToAction(nameof(BankTransfer), new { id = donHang.MaDonHang });
                }

                return RedirectToAction(nameof(OrderSuccess), new { id = donHang.MaDonHang });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Có lỗi xảy ra khi đặt hàng. Vui lòng thử lại.";
                return RedirectToAction(nameof(Checkout));
            }
        }
        // TRANG QUÉT MÃ QR & ĐẾM NGƯỢC 30 PHÚT
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> BankTransfer(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefaultAsync(d => d.MaDonHang == id && d.MaNguoiDung == userId);

            if (donHang == null) return RedirectToAction("Index", "Home");

            // Nếu đơn không còn ở trạng thái Chờ thanh toán thì chuyển về Lịch sử đơn hàng
            if (donHang.TrangThaiTt != "Chờ thanh toán")
            {
                return RedirectToAction(nameof(MyOrders));
            }

            // Tính số giây còn lại dựa trên NgayDat + 30 phút (chống reset giờ khi F5)
            var hanThanhToan = donHang.NgayDat.AddMinutes(30);
            int giayConLai = (int)(hanThanhToan - DateTime.Now).TotalSeconds;

            if (giayConLai <= 0)
            {
                await CancelOrderAndRestoreStockAsync(donHang, "Hết hạn thanh toán");
                TempData["Error"] = $"Đơn hàng #{donHang.MaDonHang} đã quá 30 phút thanh toán nên hệ thống tự động hủy.";
                return RedirectToAction(nameof(MyOrders));
            }

            ViewBag.GiayConLai = giayConLai;
            return View(donHang);
        }

        // KHÁCH BẤM "ĐÃ THANH TOÁN" -> CHUYỂN TRẠNG THÁI CHỜ ADMIN DUYỆT
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmPayment(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefaultAsync(d => d.MaDonHang == id && d.MaNguoiDung == userId);

            if (donHang == null) return RedirectToAction("Index", "Home");

            if (donHang.TrangThaiTt != "Chờ thanh toán")
            {
                return RedirectToAction(nameof(MyOrders));
            }

            // Kiểm tra lại thời hạn 30 phút ở phía Server
            if (DateTime.Now > donHang.NgayDat.AddMinutes(30))
            {
                await CancelOrderAndRestoreStockAsync(donHang, "Hết hạn thanh toán");
                TempData["Error"] = $"Đơn hàng #{donHang.MaDonHang} đã hết thời gian thanh toán và bị hủy.";
                return RedirectToAction(nameof(MyOrders));
            }

            donHang.TrangThaiTt = "Chờ xác nhận thanh toán";
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(OrderSuccess), new { id = donHang.MaDonHang });
        }

        // HỦY ĐƠN KHI HẾT 30 PHÚT HOẶC KHÁCH TỰ HỦY
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelPendingOrder(int id, bool isExpired = false)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var donHang = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .FirstOrDefaultAsync(d => d.MaDonHang == id && d.MaNguoiDung == userId);

            if (donHang != null && donHang.TrangThaiTt == "Chờ thanh toán")
            {
                string lyDo = isExpired ? "Hết hạn thanh toán" : "Đã hủy";
                await CancelOrderAndRestoreStockAsync(donHang, lyDo);
                TempData["Error"] = isExpired
                    ? $"Đơn hàng #{donHang.MaDonHang} đã hết 30 phút thanh toán và tự động bị hủy."
                    : $"Bạn đã hủy đơn hàng #{donHang.MaDonHang}.";
            }

            return RedirectToAction(nameof(MyOrders));
        }

        // Hàm phụ: Hủy đơn và hoàn trả lại số lượng tồn kho
        private async Task CancelOrderAndRestoreStockAsync(DonHang donHang, string trangThaiTt)
        {
            donHang.TrangThaiTt = trangThaiTt;
            donHang.TrangThaiVc = "Đã hủy";

            foreach (var ct in donHang.ChiTietDonHangs)
            {
                var sp = await _context.SanPhams.FindAsync(ct.MaSanPham);
                if (sp != null)
                {
                    sp.SoLuongTon += ct.SoLuong;
                }
            }

            await _context.SaveChangesAsync();
        }
        // 8. THÔNG BÁO ĐẶT HÀNG THÀNH CÔNG
        [Authorize]
        public async Task<IActionResult> OrderSuccess(int id)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return RedirectToAction("Index", "Home");
            return View(donHang);
        }

        // 9. LỊCH SỬ ĐƠN HÀNG CỦA KHÁCH
        [Authorize]
        public async Task<IActionResult> MyOrders()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var orders = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                .ThenInclude(ct => ct.MaSanPhamNavigation)
                .Where(d => d.MaNguoiDung == userId)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(orders);
        }
    }
}