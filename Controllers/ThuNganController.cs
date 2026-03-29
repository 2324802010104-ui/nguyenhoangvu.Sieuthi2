using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class ThuNganController : Controller
    {
        private MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // Giao diện bán hàng (POS)
        public ActionResult Index()
        {
            // 1. Kiểm tra quyền
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "KhachHang");

            var nv = (NhanVien)Session["TaiKhoan"];
            // Dùng Trim() để chắc chắn
            if (nv.ChucVu.Trim() != "Thu ngân") return RedirectToAction("Index", "Home");

            ViewBag.TenNV = nv.HoTen;

            // 2. Lấy danh sách sản phẩm để bán
            // Chỉ lấy sản phẩm còn hàng (>0)
            var sanpham = db.SanPhams.Where(n => n.SoLuongTon > 0).ToList();

            return View(sanpham);
        }
        // Action lưu đơn hàng (Nhận từ AJAX)
        [HttpPost]
        public JsonResult LuuDonHang(List<ChiTietBanHang> gioHang)
        {
            try
            {
                if (gioHang == null || gioHang.Count == 0)
                {
                    return Json(new { success = false, message = "Giỏ hàng rỗng" });
                }

                // 1. Tạo Đơn Hàng Mới
                DonHang dh = new DonHang();
                dh.NgayDat = DateTime.Now;
                // Lấy ID nhân viên từ Session (nếu có lưu)
                var nv = (NhanVien)Session["TaiKhoan"];
                // Nếu DB bạn chưa có cột MaNV trong DonHang thì bỏ qua dòng này
                // dh.MaNV = nv.MaNV; 

                dh.TrangThai = "Đã giao"; // Bán tại quầy là giao luôn
                dh.DaThanhToan = true;    // Thu tiền luôn
                dh.MaKH = 1; // 1 là Khách lẻ vãng lai (Bạn nên tạo sẵn 1 khách tên "Khách lẻ" trong DB)

                // Tính tổng tiền
                decimal tongTien = 0;

                db.DonHangs.Add(dh);
                db.SaveChanges(); // Lưu để lấy MaDH tự sinh

                // 2. Lưu Chi Tiết Đơn Hàng & Trừ Kho
                foreach (var item in gioHang)
                {
                    // Lưu chi tiết
                    ChiTietDonHang ct = new ChiTietDonHang();
                    ct.MaDH = dh.MaDH;
                    ct.MaSP = item.id;
                    ct.SoLuong = item.soLuong;
                    ct.DonGia = item.gia; // Giá tại thời điểm bán
                    ct.DonGia= item.soLuong * item.gia;

                    db.ChiTietDonHangs.Add(ct);

                    // Trừ tồn kho
                    var sp = db.SanPhams.Find(item.id);
                    if (sp != null)
                    {
                        sp.SoLuongTon -= item.soLuong;
                    }

                    tongTien += (decimal)ct.DonGia;
                }

                // Cập nhật lại tổng tiền cho đơn hàng
                dh.TongTien = tongTien;
                db.SaveChanges();

                return Json(new { success = true, maDH = dh.MaDH });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Class phụ để hứng dữ liệu JSON từ JavaScript gửi lên
        public class ChiTietBanHang
        {
            public int id { get; set; }
            public string ten { get; set; }
            public int soLuong { get; set; }
            public decimal gia { get; set; }
        }
    }
}