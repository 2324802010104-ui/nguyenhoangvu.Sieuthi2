using System.Linq;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class QuanLyDonHangController : Controller
    {
        MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // Xem danh sách đơn hàng
        public ActionResult Index()
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");
            var donhangs = db.DonHangs.OrderByDescending(n => n.NgayDat).ToList();
            return View(donhangs);
        }

        // Duyệt đơn hàng (Đổi trạng thái)
        public ActionResult DuyetDon(int id)
        {
            var dh = db.DonHangs.Find(id);
            if (dh != null)
            {
                dh.TrangThai = "Đang giao hàng"; // Hoặc "Đã hoàn tất"
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Xem chi tiết đơn hàng (Bạn tự làm thêm View này nhé)
        public ActionResult ChiTiet(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");

            var donhang = db.DonHangs.Find(id);
            if (donhang == null) return HttpNotFound(); // Nếu ko tìm thấy thì trả về 404

            var chitiet = db.ChiTietDonHangs.Where(n => n.MaDH == id).ToList();

            ViewBag.DonHang = donhang;

            return View(chitiet);
        }

        public ActionResult InHoaDon(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");

            var donhang = db.DonHangs.Find(id);
            if (donhang == null) return HttpNotFound();

            // Lấy chi tiết đơn hàng
            var chitiet = db.ChiTietDonHangs.Where(n => n.MaDH == id).ToList();

            // Truyền danh sách chi tiết sang View, Đơn hàng gốc dùng ViewBag
            ViewBag.DonHang = donhang;

            return View(chitiet);
        }

    }
}