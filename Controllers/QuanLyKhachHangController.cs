using System;
using System.Linq;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models; // Nhớ đổi namespace nếu bạn đặt tên khác

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class QuanLyKhachHangController : Controller
    {
        MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // 1. HIỂN THỊ DANH SÁCH KHÁCH HÀNG
        public ActionResult Index()
        {
            // Kiểm tra xem đã đăng nhập Admin chưa
            if (Session["Admin"] == null)
            {
                return RedirectToAction("DangNhap", "KhachHang");
            }

            // Lấy danh sách khách hàng, người mới đăng ký hiện lên đầu
            var listKhach = db.KhachHangs.OrderByDescending(n => n.MaKH).ToList();

            return View(listKhach);
        }

        // 2. XÓA KHÁCH HÀNG
        public ActionResult Xoa(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");

            var kh = db.KhachHangs.Find(id);
            if (kh != null)
            {
                try
                {
                    db.KhachHangs.Remove(kh);
                    db.SaveChanges();
                }
                catch (Exception)
                {
                    // Nếu khách này đã có đơn hàng thì không xóa được (do ràng buộc SQL)
                    // Bạn có thể xử lý thông báo lỗi ở đây nếu muốn
                }
            }
            return RedirectToAction("Index");
        }
        // Xem sổ nợ cá nhân
        public ActionResult SoCongNo()
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap");

            KhachHang kh = (KhachHang)Session["TaiKhoan"];

            // Lấy lại thông tin mới nhất từ DB (để thấy nợ vừa mua xong)
            var khMoi = db.KhachHangs.Find(kh.MaKH);

            // Lấy lịch sử giao dịch nợ của riêng khách này
            var lichSu = db.LichSuCongNoes.Where(n => n.MaKH == kh.MaKH).OrderByDescending(n => n.NgayGiaoDich).ToList();

            ViewBag.TongNo = khMoi.CongNo;
            ViewBag.HanMuc = khMoi.HanMucTinDung;

            return View(lichSu);
        }
    }
}