using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class GioHangController : Controller
    {
        MiniMartDBEntities2 db = new   MiniMartDBEntities2();

        // 1. Lấy giỏ hàng từ Session
        public List<GioHang> LayGioHang()
        {
            List<GioHang> lstGioHang = Session["GioHang"] as List<GioHang>;
            if (lstGioHang == null)
            {
                // Nếu chưa có giỏ hàng thì tạo mới
                lstGioHang = new List<GioHang>();
                Session["GioHang"] = lstGioHang;
            }
            return lstGioHang;
        }

        // 2. Thêm hàng vào giỏ
        // Mở GioHangController.cs
        public ActionResult ThemGioHang(int iMaSP, string strURL)
        {
            // Kiểm tra đăng nhập
            if (Session["TaiKhoan"] == null)
            {
                TempData["ThongBao"] = "Bạn cần đăng nhập trước khi thêm giỏ hàng!";
                return RedirectToAction("DangNhap", "KhachHang");
            }

            List<GioHang> lstGioHang = LayGioHang();
            GioHang sanpham = lstGioHang.Find(n => n.iMaSP == iMaSP);

            if (sanpham == null)
            {
                sanpham = new GioHang(iMaSP);

                var sp = db.SanPhams.Find(iMaSP);
                decimal giaChuan = sp.GiaBan ?? 0;

                KhachHang kh = (KhachHang)Session["TaiKhoan"];
                var giaRieng = db.GiaRiengs.SingleOrDefault(n => n.MaKH == kh.MaKH && n.MaSP == iMaSP);
                if (giaRieng != null)
                {
                    giaChuan = (decimal)giaRieng.GiaBanRieng;
                }

                sanpham.dDonGia = (double)giaChuan; // Gán giá đã xử lý
                lstGioHang.Add(sanpham);
            }
            else
            {
                sanpham.iSoLuong++;
            }

            return Redirect(strURL); // Quay lại trang hiện tại
        }

        public ActionResult GioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();

            
            ViewBag.TongSoLuong = lstGioHang.Sum(n => n.iSoLuong);
            ViewBag.TongTien = lstGioHang.Sum(n => n.dThanhTien);

            return View(lstGioHang);
        }

        // 4. Xóa giỏ hàng
        public ActionResult XoaGioHang(int iMaSP)
        {
            List<GioHang> lstGioHang = LayGioHang();
            GioHang sanpham = lstGioHang.SingleOrDefault(n => n.iMaSP == iMaSP);
            if (sanpham != null)
            {
                lstGioHang.Remove(sanpham);
            }
            return RedirectToAction("GioHang");
        }

        // 5. Đặt hàng (Lưu vào Database)
        // Thêm tham số phuongThucTT vào hàm (Mặc định là TienMat)
        public ActionResult DatHang(string phuongThucTT = "TienMat")
        {
            // ... (Các đoạn kiểm tra đăng nhập/giỏ hàng giữ nguyên) ...

            KhachHang khSession = (KhachHang)Session["TaiKhoan"];
            List<GioHang> gh = LayGioHang();

            // Tính tổng tiền đơn hàng
            decimal tongTien = (decimal)gh.Sum(n => n.dThanhTien);

            // ================== [MỚI THÊM 1] KIỂM TRA HẠN MỨC NỢ ==================
            // Phải kiểm tra trước khi Lưu đơn hàng. Nếu vượt hạn mức thì đuổi về ngay.
            if (phuongThucTT == "GhiNo")
            {
                var khCheck = db.KhachHangs.Find(khSession.MaKH);
                decimal noHienTai = khCheck.CongNo ?? 0;
                decimal hanMuc = khCheck.HanMucTinDung ?? 5000000; // Mặc định 5 triệu

                if (noHienTai + tongTien > hanMuc)
                {
                    TempData["Loi"] = "Vượt quá hạn mức nợ cho phép! Vui lòng thanh toán bớt nợ cũ.";
                    return RedirectToAction("GioHang");
                }
            }
            // ======================================================================

            // 1. LƯU ĐƠN HÀNG (CODE CŨ - GIỮ NGUYÊN)
            DonHang ddh = new DonHang();
            ddh.MaKH = khSession.MaKH;
            ddh.NgayDat = DateTime.Now;
            ddh.TongTien = tongTien;
            ddh.TrangThai = "Chờ xác nhận";

            // [MỚI THÊM NHỎ] Nếu ghi nợ thì đánh dấu chưa thanh toán
            if (phuongThucTT == "GhiNo") ddh.DaThanhToan = false;

            db.DonHangs.Add(ddh);
            db.SaveChanges();

            // 2. LƯU CHI TIẾT & TRỪ KHO (CODE CŨ - GIỮ NGUYÊN)
            foreach (var item in gh)
            {
                ChiTietDonHang ct = new ChiTietDonHang();
                ct.MaDH = ddh.MaDH;
                ct.MaSP = item.iMaSP;
                ct.SoLuong = item.iSoLuong;
                ct.DonGia = (decimal)item.dDonGia;
                db.ChiTietDonHangs.Add(ct);

                // Trừ tồn kho
                var spKho = db.SanPhams.Find(item.iMaSP);
                if (spKho != null) spKho.SoLuongTon -= item.iSoLuong;
            }
            db.SaveChanges();

            // --- PHẦN TÍCH ĐIỂM & XÉT VIP & CÔNG NỢ ---
            // Tìm lại khách hàng trong DB để cập nhật
            var khUpdate = db.KhachHangs.Find(khSession.MaKH);
            if (khUpdate != null)
            {
                // A. Tích điểm (CODE CŨ - GIỮ NGUYÊN)
                int diemMoi = (int)(tongTien / 10000);
                khUpdate.DiemTichLuy = (khUpdate.DiemTichLuy ?? 0) + diemMoi;

                // B. Xét VIP (CODE CŨ - GIỮ NGUYÊN)
                if (tongTien >= 100000)
                {
                    khUpdate.LoaiThanhVien = "VIP";
                }

                // ================== [MỚI THÊM 2] CẬP NHẬT CÔNG NỢ ==================
                if (phuongThucTT == "GhiNo")
                {
                    // 1. Cộng thêm nợ vào tài khoản khách
                    khUpdate.CongNo = (khUpdate.CongNo ?? 0) + tongTien;

                    // 2. Ghi vào bảng Lịch Sử (Để Admin theo dõi)
                    LichSuCongNo ls = new LichSuCongNo();
                    ls.MaKH = khUpdate.MaKH;
                    ls.NgayGiaoDich = DateTime.Now;
                    ls.SoTien = tongTien; // Số dương = Tăng nợ
                    ls.NoiDung = "Mua đơn hàng #" + ddh.MaDH;
                    ls.NguoiThucHien = "Khách tự đặt";

                    // Lưu ý: Nếu db.LichSuCongNo báo đỏ, hãy thử db.LichSuCongNoes hoặc db.LichSuCongNos
                    db.LichSuCongNoes.Add(ls);
                }
                // ===================================================================

                db.SaveChanges(); // Lưu thông tin khách hàng mới

                // Cập nhật lại Session
                Session["TaiKhoan"] = khUpdate;
            }
            // --------------------------------------

            Session["GioHang"] = null;
            return RedirectToAction("XacNhanDonHang", "GioHang");
        }
        public ActionResult XacNhanDonHang()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CapNhatGioHang(int iMaSP, FormCollection f)
        {
            // Lấy giỏ hàng từ session
            List<GioHang> lstGioHang = LayGioHang();

            // Tìm sản phẩm cần cập nhật
            GioHang sanpham = lstGioHang.SingleOrDefault(n => n.iMaSP == iMaSP);

            // Nếu tìm thấy thì sửa số lượng
            if (sanpham != null)
            {
                // Lấy số lượng từ thẻ input có name="txtSoLuong"
                sanpham.iSoLuong = int.Parse(f["txtSoLuong"].ToString());
            }

            return RedirectToAction("GioHang");
        }

        // 6. XÓA TẤT CẢ GIỎ HÀNG (Hàm mới)
        public ActionResult XoaTatCaGioHang()
        {
            List<GioHang> lstGioHang = LayGioHang();
            lstGioHang.Clear();
            return RedirectToAction("GioHang");
        }
    }
}