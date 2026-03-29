using System;
using System.Linq;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class QuanLyCongNoController : Controller
    {
        MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // 1. DANH SÁCH KHÁCH ĐANG NỢ (DASHBOARD)
        public ActionResult Index()
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");

            // Lấy danh sách khách có nợ > 0, sắp xếp người nợ nhiều nhất lên đầu
            // Lưu ý: Kiểm tra db.KhachHang hay db.KhachHangs
            var listConNo = db.KhachHangs
                              .Where(n => n.CongNo > 0)
                              .OrderByDescending(n => n.CongNo)
                              .ToList();

            // Tính tổng nợ phải thu để hiển thị thống kê
            ViewBag.TongNoPhaiThu = listConNo.Sum(n => n.CongNo);

            return View(listConNo);
        }

        // 2. XỬ LÝ THU TIỀN (Khi Admin bấm nút "Thu tiền")
        [HttpPost]
        public ActionResult ThuTien(int maKH, decimal soTienTra, string noiDung)
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");

            var kh = db.KhachHangs.Find(maKH);
            if (kh != null && soTienTra > 0)
            {
                // A. Trừ nợ trong tài khoản khách
                kh.CongNo = (kh.CongNo ?? 0) - soTienTra;
                if (kh.CongNo < 0) kh.CongNo = 0; // Không để nợ âm

                // B. Ghi lịch sử giao dịch
                LichSuCongNo ls = new LichSuCongNo();
                ls.MaKH = maKH;
                ls.NgayGiaoDich = DateTime.Now;
                ls.SoTien = -soTienTra; // Số âm nghĩa là nợ giảm (Trả tiền)
                ls.NoiDung = string.IsNullOrEmpty(noiDung) ? "Khách thanh toán nợ" : noiDung;

                // Lấy tên Admin đang đăng nhập để ghi nhận
                var admin = (KhachHang)Session["Admin"];
                ls.NguoiThucHien = "Admin: " + admin.HoTen;

                // Lưu ý: Kiểm tra db.LichSuCongNo hay db.LichSuCongNoes
                db.LichSuCongNoes.Add(ls);

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // 3. XEM LỊCH SỬ NỢ CỦA 1 KHÁCH HÀNG
        public ActionResult LichSu(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");

            var kh = db.KhachHangs.Find(id);
            if (kh == null) return HttpNotFound();

            ViewBag.KhachHang = kh;

            var lichSu = db.LichSuCongNoes
                           .Where(n => n.MaKH == id)
                           .OrderByDescending(n => n.NgayGiaoDich)
                           .ToList();

            return View(lichSu);
        }
    }
}