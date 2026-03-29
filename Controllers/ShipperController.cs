using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class ShipperController : Controller
    {
        private MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // Trang chủ: Danh sách đơn hàng cần giao
        public ActionResult Index()
        {
            // 1. Kiểm tra quyền (Giữ nguyên code cũ)
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "KhachHang");
            var nv = (NhanVien)Session["TaiKhoan"];
            // ... check quyền ...

            ViewBag.TenShipper = nv.HoTen;

            // 2. Lấy danh sách CẦN GIAO (Model chính)
            var donCanGiao = db.DonHangs
                               .Where(n => n.TrangThai == "Đang giao")
                               .OrderBy(n => n.NgayDat)
                               .ToList();

            // 3. Lấy danh sách LỊCH SỬ (Gửi qua ViewBag)
            // Lấy đơn đã giao hoặc thất bại
            var lichSu = db.DonHangs
                           .Where(n => n.TrangThai == "Đã giao" || n.TrangThai == "Giao thất bại")
                           .OrderByDescending(n => n.NgayDat) // Đơn mới nhất lên đầu
                           .Take(20) // Chỉ lấy 20 đơn gần nhất cho nhẹ
                           .ToList();

            ViewBag.LichSu = lichSu;

            return View(donCanGiao);
        }

        // Action: Xác nhận giao hàng thành công
        public ActionResult XacNhanGiao(int maDH)
        {
            var donHang = db.DonHangs.Find(maDH);
            if (donHang != null)
            {
                donHang.TrangThai = "Đã giao";
                donHang.DaThanhToan = true; // Thu tiền mặt (COD)

                // Lưu lại ai là người giao (nếu DB có cột MaShipper)
                // donHang.MaShipper = ((NhanVien)Session["TaiKhoan"]).MaNV;

                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Action: Báo cáo giao thất bại (Khách không nghe máy, bom hàng...)
        public ActionResult GiaoThatBai(int maDH, string lyDo)
        {
            var donHang = db.DonHangs.Find(maDH);
            if (donHang != null)
            {
                donHang.TrangThai = "Giao thất bại";
                // Bạn có thể lưu lý do vào ghi chú nếu muốn
                // donHang.GhiChu = lyDo;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        // Action: Trang cá nhân Shipper
        public ActionResult CaNhan()
        {
            // 1. Kiểm tra đăng nhập
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "KhachHang");
            var nv = (NhanVien)Session["TaiKhoan"];

            // 2. Tính toán thống kê
            // Đếm tổng số đơn đã giao thành công của shipper này (nếu có check theo MaNV)
            // Ở đây mình tạm đếm tất cả đơn đã giao trong hệ thống (demo)
            var donDaGiao = db.DonHangs.Where(n => n.TrangThai == "Đã giao").ToList();

            ViewBag.TongDonGiao = donDaGiao.Count;

            // Tính tổng tiền thu hộ (COD)
            decimal tongTien = 0;
            if (donDaGiao.Count > 0)
            {
                tongTien = donDaGiao.Sum(n => (decimal?)n.TongTien) ?? 0;
            }
            ViewBag.TongTienThu = tongTien;

            // Truyền thông tin nhân viên sang View
            return View(nv);
        }
        // Action: ChiTietDonHang
        // Sửa int thành int? để tránh lỗi nếu lỡ đường dẫn không có ID
        public ActionResult ChiTietDonHang(int? maDH)
        {
            // 1. Nếu không có mã đơn hàng -> Đuổi về trang chủ Shipper
            if (maDH == null)
            {
                return RedirectToAction("Index");
            }

            // 2. Tìm đơn hàng (Lúc này maDH.Value là lấy giá trị thật ra)
            DonHang dh = db.DonHangs.SingleOrDefault(d => d.MaDH == maDH.Value);

            if (dh == null)
            {
                TempData["ThongBao"] = "Không tìm thấy đơn hàng này!";
                return RedirectToAction("Index");
            }

            // 3. Lấy danh sách Chi tiết đơn hàng
            // Nhớ sửa db.ChiTietDonHangs thành db.ChiTietDonHang nếu DB là số ít
            List<ChiTietDonHang> ctDh = db.ChiTietDonHangs.Where(ct => ct.MaDH == maDH.Value).ToList();

            // 4. Gán Chi tiết vào ViewBag
            ViewBag.ChiTiet = ctDh;

            // 5. Trả về View
            return View(dh);
        }
    }
}