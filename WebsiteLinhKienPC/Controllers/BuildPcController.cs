using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using WebsiteLinhKienPC.Models;

namespace WebsiteLinhKienPC.Controllers
{
    public class BuildPcController : Controller
    {
        private readonly QlLinhKienMayTinhContext _context;
        private const string BUILD_SESSION_KEY = "BUILD_PC_CONFIG";

        public BuildPcController(QlLinhKienMayTinhContext context)
        {
            _context = context;
        }

        // Đọc cấu hình đang chọn từ Session (Key = MaDanhMuc, Value = MaSanPham)
        private Dictionary<int, int> GetBuildSession()
        {
            var json = HttpContext.Session.GetString(BUILD_SESSION_KEY);
            if (string.IsNullOrEmpty(json))
                return new Dictionary<int, int>();

            return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
        }

        // Lưu cấu hình vào Session
        private void SaveBuildSession(Dictionary<int, int> build)
        {
            HttpContext.Session.SetString(BUILD_SESSION_KEY, JsonSerializer.Serialize(build));
        }

        // 1. TRANG BUILD PC CHÍNH
        public async Task<IActionResult> Index()
        {
            var danhMucs = await _context.DanhMucs.OrderBy(d => d.MaDanhMuc).ToListAsync();
            var sanPhams = await _context.SanPhams
                .Include(s => s.MaThuongHieuNavigation)
                .Where(s => s.TrangThai == 1 && s.SoLuongTon > 0)
                .ToListAsync();
            var thongSos = await _context.ThongSoKyThuats.ToListAsync();

            var selectedIds = GetBuildSession();

            // Lấy danh sách đối tượng SanPham đã chọn tương ứng với từng Danh mục
            var selectedProducts = new Dictionary<int, SanPham>();
            decimal tongTien = 0;

            foreach (var item in selectedIds)
            {
                var sp = sanPhams.FirstOrDefault(s => s.MaSanPham == item.Value);
                if (sp != null)
                {
                    selectedProducts[item.Key] = sp;
                    tongTien += sp.GiaBan;
                }
            }

            // Kiểm tra tương thích cơ bản (Socket CPU vs Mainboard, Chuẩn RAM Mainboard vs RAM)
            var warnings = CheckCompatibility(selectedProducts.Values.ToList(), thongSos);

            ViewBag.DanhMucs = danhMucs;
            ViewBag.AllProducts = sanPhams;
            ViewBag.SelectedProducts = selectedProducts;
            ViewBag.TongTien = tongTien;
            ViewBag.Warnings = warnings;

            return View();
        }

        // 2. CHỌN LINH KIỆN CHO 1 DANH MỤC
        [HttpPost]
        public IActionResult SelectProduct(int maDanhMuc, int maSanPham)
        {
            var build = GetBuildSession();
            build[maDanhMuc] = maSanPham;
            SaveBuildSession(build);
            return RedirectToAction(nameof(Index));
        }

        // 3. BỎ CHỌN 1 LINH KIỆN
        [HttpPost]
        public IActionResult RemoveProduct(int maDanhMuc)
        {
            var build = GetBuildSession();
            if (build.ContainsKey(maDanhMuc))
            {
                build.Remove(maDanhMuc);
                SaveBuildSession(build);
            }
            return RedirectToAction(nameof(Index));
        }

        // 4. LÀM MỚI TOÀN BỘ CẤU HÌNH
        [HttpPost]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(BUILD_SESSION_KEY);
            return RedirectToAction(nameof(Index));
        }

        // Hàm phụ: Kiểm tra tương thích linh kiện từ bảng THONG_SO_KY_THUAT
        private List<string> CheckCompatibility(List<SanPham> selected, List<ThongSoKyThuat> allSpecs)
        {
            var warnings = new List<string>();
            if (selected.Count < 2) return warnings;

            // Nhóm các thông số "Socket" của những sản phẩm đã chọn
            var sockets = selected
                .Select(sp => new
                {
                    sp.TenSanPham,
                    Val = allSpecs.FirstOrDefault(t => t.MaSanPham == sp.MaSanPham && t.TenThongSo == "Socket")?.GiaTri
                })
                .Where(x => !string.IsNullOrEmpty(x.Val))
                .ToList();

            if (sockets.Select(x => x.Val).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1)
            {
                warnings.Add("Cảnh báo Socket không tương thích: " +
                    string.Join(" khác với ", sockets.Select(x => $"{x.TenSanPham} ({x.Val})")));
            }

            // Nhóm các thông số "Chuẩn RAM" của những sản phẩm đã chọn
            var ramTypes = selected
                .Select(sp => new
                {
                    sp.TenSanPham,
                    Val = allSpecs.FirstOrDefault(t => t.MaSanPham == sp.MaSanPham && t.TenThongSo == "Chuẩn RAM")?.GiaTri
                })
                .Where(x => !string.IsNullOrEmpty(x.Val))
                .ToList();

            if (ramTypes.Select(x => x.Val).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1)
            {
                warnings.Add("Cảnh báo chuẩn RAM không tương thích: " +
                    string.Join(" khác với ", ramTypes.Select(x => $"{x.TenSanPham} ({x.Val})")));
            }

            return warnings;
        }
    }
}