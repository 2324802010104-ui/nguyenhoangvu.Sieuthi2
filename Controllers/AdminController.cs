using System;
using System.Linq; // Quan trọng: Phải có thư viện này mới dùng được .Count(), .Sum()
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class AdminController : Controller
    {
        // --- BẠN THIẾU DÒNG KHAI BÁO NÀY ---
        MiniMartDBEntities2 db = new MiniMartDBEntities2();
        // ------------------------------------

        // Trang chủ quản trị (Dashboard)
        public ActionResult Index()
        {
            // 1. Kiểm tra đăng nhập
            if (Session["Admin"] == null)
            {
                return RedirectToAction("DangNhap", "KhachHang");
            }

            // 2. Tính toán số liệu thống kê (Gửi qua ViewBag)
            // Lưu ý: Mình đã sửa DonHangs thành DonHang (bỏ chữ s) cho đồng bộ
            ViewBag.TongDonHang = db.DonHangs.Count();
            ViewBag.TongKhach = db.KhachHangs.Count();
            ViewBag.ChuaDuyet = db.DonHangs.Count(n => n.TrangThai == "Chờ xác nhận");

            // Tính doanh thu (xử lý null nếu chưa có đơn nào)
            var doanhThu = db.DonHangs.Sum(n => (decimal?)n.TongTien);
            ViewBag.DoanhThu = doanhThu.GetValueOrDefault(0);

            // 3. Lấy 5 đơn hàng mới nhất (Gửi qua Model)
            var donHangMoi = db.DonHangs.OrderByDescending(n => n.NgayDat).Take(5).ToList();

            // Gửi danh sách đơn hàng sang View
            return View(donHangMoi);
        }
    }
}