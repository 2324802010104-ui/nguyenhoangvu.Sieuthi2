using System;
using System.Linq;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class CSKHController : Controller
    {
        private MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // Trang chủ: Dashboard CSKH & Tra cứu
        public ActionResult Index(string tuKhoa)
        {
            // 1. Kiểm tra quyền
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "KhachHang");
            var nv = (NhanVien)Session["TaiKhoan"];
            if (nv.ChucVu.Trim() != "CSKH" && nv.ChucVu.Trim() != "Support")
                return RedirectToAction("Index", "Home");

            ViewBag.TenNV = nv.HoTen;

            // 2. Thống kê nhanh để hiển thị đầu trang
            ViewBag.DonCanXuLy = db.DonHangs.Count(n => n.TrangThai == "Khiếu nại" || n.TrangThai == "Đổi trả");
            ViewBag.DonMoi = db.DonHangs.Count(n => n.TrangThai == "Chờ xác nhận");

            // 3. Logic Tìm kiếm (Nếu có từ khóa)
            var query = db.DonHangs.AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                // Tìm theo Mã Đơn Hàng (số) hoặc SĐT Khách Hàng (chuỗi)
                // Lưu ý: Nếu tìm Mã ĐH phải parse sang int
                int maDH;
                bool isNumber = int.TryParse(tuKhoa, out maDH);

                if (isNumber)
                {
                    query = query.Where(n => n.MaDH == maDH || n.KhachHang.SDT.Contains(tuKhoa));
                }
                else
                {
                    query = query.Where(n => n.KhachHang.SDT.Contains(tuKhoa) || n.KhachHang.HoTen.Contains(tuKhoa));
                }
            }
            else
            {
                // Mặc định hiển thị 10 đơn mới nhất
                query = query.OrderByDescending(n => n.NgayDat).Take(10);
            }

            return View(query.ToList());
        }

        // Xem chi tiết & Xử lý khiếu nại
        public ActionResult XuLyDonHang(int id)
        {
            var donHang = db.DonHangs.Find(id);
            if (donHang == null) return RedirectToAction("Index");

            // Lấy chi tiết sản phẩm
            ViewBag.ChiTiet = db.ChiTietDonHangs.Where(n => n.MaDH == id).ToList();

            return View(donHang);
        }

        // Action Cập nhật trạng thái/Ghi chú (POST)
        [HttpPost]
        public ActionResult CapNhatHoTro(int maDH, string trangThai, string ghiChu)
        {
            var donHang = db.DonHangs.Find(maDH);
            if (donHang != null)
            {
                donHang.TrangThai = trangThai;

                // Nếu DB bạn có cột GhiChu thì dùng dòng dưới:
                // donHang.GhiChu = ghiChu; 

                // Nếu chưa có cột GhiChu, bạn có thể cộng dồn vào DiaChiGiaoHang (Mẹo tạm thời)
                // donHang.DiaChiNhan += " [Note CSKH: " + ghiChu + "]";

                db.SaveChanges();
                TempData["ThongBao"] = "✅ Đã cập nhật trạng thái đơn #" + maDH;
            }
            return RedirectToAction("XuLyDonHang", new { id = maDH });
        }
    }
}