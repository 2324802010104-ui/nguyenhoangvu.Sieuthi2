using System;
using System.Linq;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models; 

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class KhachHangController : Controller
    {
        private MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // 1. ĐĂNG KÝ (GET: Hiển thị form)
        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        // 1. ĐĂNG KÝ (POST: Xử lý dữ liệu)
        [HttpPost]
        public ActionResult DangKy(KhachHang kh)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem số điện thoại đã tồn tại chưa
                var check = db.KhachHangs.FirstOrDefault(s => s.SDT == kh.SDT);
                if (check == null)
                {
                    db.KhachHangs.Add(kh);
                    db.SaveChanges();
                    return RedirectToAction("DangNhap"); // Đăng ký xong chuyển qua đăng nhập
                }
                else
                {
                    ViewBag.Error = "Số điện thoại này đã được đăng ký!";
                    return View();
                }
            }
            return View();
        }

        // 2. ĐĂNG NHẬP (GET: Hiển thị form)
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        // 2. ĐĂNG NHẬP (POST: Xử lý login)
        [HttpPost]
        public ActionResult DangNhap(string sdt, string matkhau)
        {
            // 1. Tìm nhân viên
            var nhanVien = db.NhanViens.SingleOrDefault(n => n.TaiKhoan == sdt && n.MatKhau == matkhau);

            if (nhanVien != null)
            {
                Session["TaiKhoan"] = nhanVien;
                Session["ChucVu"] = nhanVien.ChucVu;
                Session["TenNV"] = nhanVien.HoTen;

                switch (nhanVien.ChucVu)
                {
                    case "Admin":
                    case "Quản lý":
                        Session["Admin"] = nhanVien; // nếu bạn dùng Session này ở controller admin
                        return RedirectToAction("Index", "Admin");

                    case "Thủ Kho":
                        return RedirectToAction("Index", "NhanVienkho"); // Controller Nhân viên kho
                    case "Thu ngân":
                        // Chuyển sang trang Bán hàng (POS)
                        return RedirectToAction("Index", "ThuNgan");
                    case "CSKH":
                    case "Support": // Đề phòng bạn đặt tên tiếng Anh
                        return RedirectToAction("Index", "CSKH");
                    case "Giao hàng":
                    case "Shipper":
                        return RedirectToAction("Index", "Shipper");

                    default:
                        TempData["ThongBao"] = "Chức vụ không hợp lệ!";
                        return RedirectToAction("DangNhap");
                }
            }

            // 2. Nếu không phải nhân viên → tìm khách hàng
            var khach = db.KhachHangs.SingleOrDefault(n => n.SDT == sdt && n.MatKhau == matkhau);
            if (khach != null)
            {
                Session["TaiKhoan"] = khach;
                Session["ChucVu"] = "KhachHang";
                return RedirectToAction("Index", "SieuThi");
            }

            // 3. Sai hết
            ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }

        public ActionResult DangXuat()
        {
            Session.Clear(); // Xóa session
            return RedirectToAction("Index", "SieuThi");
        }
        public ActionResult LichSuDonHang()
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap");

            KhachHang kh = (KhachHang)Session["TaiKhoan"];

            // Lấy danh sách đơn hàng của khách này
            var listDonHang = db.DonHangs.Where(n => n.MaKH == kh.MaKH).OrderByDescending(n => n.NgayDat).ToList();

            return View(listDonHang);
        }
        // Xem chi tiết 1 đơn hàng cụ thể
        public ActionResult ChiTietDonHang(int id)
        {
            // 1. Kiểm tra đăng nhập
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "KhachHang");
            }

            // 2. Lấy thông tin đơn hàng theo ID
            var donhang = db.DonHangs.Find(id);

            // 3. Bảo mật: Kiểm tra xem đơn hàng này có đúng là của khách đang đăng nhập không?
            // (Tránh trường hợp ông A gõ ID đơn hàng của ông B để xem trộm)
            KhachHang kh = (KhachHang)Session["TaiKhoan"];
            if (donhang == null || donhang.MaKH != kh.MaKH)
            {
                return RedirectToAction("LichSuDonHang");
            }

            // 4. Lấy danh sách sản phẩm trong đơn hàng đó
            // (Kết bảng ChiTietDonHang với bảng SanPham để lấy tên, ảnh)
            var chitiet = db.ChiTietDonHangs.Where(n => n.MaDH == id).ToList();

            // Gửi thông tin Đơn hàng gốc qua ViewBag để hiển thị ở tiêu đề
            ViewBag.DonHang = donhang;

            return View(chitiet);
        }
        public ActionResult SoCongNo()
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap");

            // Lấy user từ Session để biết ID là ai
            KhachHang khSession = (KhachHang)Session["TaiKhoan"];

            // --- SỬA ĐOẠN NÀY ---
            // SAI: var kh = khSession; (Dữ liệu cũ)

            // ĐÚNG: Truy vấn lại Database để lấy số nợ mới nhất vừa cập nhật
            var khMoiNhat = db.KhachHangs.Find(khSession.MaKH);
            // --------------------

            // Lấy lịch sử
            var lichSu = db.LichSuCongNoes
                           .Where(n => n.MaKH == khSession.MaKH)
                           .OrderByDescending(n => n.NgayGiaoDich)
                           .ToList();

            // Truyền dữ liệu MỚI NHẤT sang View
            ViewBag.TongNo = khMoiNhat.CongNo;           // Lấy từ khMoiNhat
            ViewBag.HanMuc = khMoiNhat.HanMucTinDung;    // Lấy từ khMoiNhat

            return View(lichSu);
        }
        [HttpGet]
        public ActionResult CaNhan()
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap");

            // Lấy thông tin mới nhất từ Database (tránh trường hợp Session lưu dữ liệu cũ)
            var khSession = (KhachHang)Session["TaiKhoan"];
            var kh = db.KhachHangs.Find(khSession.MaKH);

            return View(kh);
        }

        // 2. Xử lý cập nhật thông tin (Tên, Địa chỉ, Email...)
        [HttpPost]
        public ActionResult CapNhatThongTin(KhachHang khachHangForm)
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap");

            // Tìm khách hàng trong DB
            var khInDb = db.KhachHangs.Find(khachHangForm.MaKH);

            if (khInDb != null)
            {
                // Cập nhật các trường cho phép sửa
                khInDb.HoTen = khachHangForm.HoTen;
                khInDb.DiaChi = khachHangForm.DiaChi;
                khInDb.Email = khachHangForm.Email; // Nếu có cột này
                                                    // Lưu ý: Không cho sửa SĐT (vì là tên đăng nhập) và Mật khẩu ở đây

                db.SaveChanges();

                // Cập nhật lại Session để hiển thị tên mới trên menu ngay lập tức
                Session["TaiKhoan"] = khInDb;
                Session["TenNV"] = khInDb.HoTen; // Nếu bạn dùng biến này để hiển thị tên

                TempData["ThongBao"] = "Cập nhật thông tin thành công!";
            }

            return RedirectToAction("CaNhan");
        }
        // 1. Hàm Thêm vào yêu thích (Gắn vào nút trái tim)
        public ActionResult ThemYeuThich(int maSP)
        {
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "KhachHang"); // Chưa đăng nhập thì bắt đăng nhập
            }

            KhachHang kh = (KhachHang)Session["TaiKhoan"];

            // Kiểm tra xem đã thích chưa
            var check = db.YeuThiches.FirstOrDefault(x => x.MaKH == kh.MaKH && x.MaSP == maSP);

            if (check == null)
            {
                // Nếu chưa có thì thêm mới
                YeuThich yt = new YeuThich();
                yt.MaKH = kh.MaKH;
                yt.MaSP = maSP;
                yt.NgayThem = DateTime.Now;
                db.YeuThiches.Add(yt);
                db.SaveChanges();
                TempData["ThongBao"] = "Đã thêm vào danh sách yêu thích!";
            }
            else
            {
                // Nếu có rồi thì xóa đi (Bỏ thích)
                db.YeuThiches.Remove(check);
                db.SaveChanges();
                TempData["ThongBao"] = "Đã bỏ thích sản phẩm!";
            }

            // Quay lại trang chi tiết sản phẩm đó
            return RedirectToAction("ChiTiet", "SieuThi", new { id = maSP });
        }

        // 2. Hàm Hiển thị danh sách yêu thích (Trong trang cá nhân)
        public ActionResult SanPhamYeuThich()
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap");

            KhachHang kh = (KhachHang)Session["TaiKhoan"];

            // Lấy danh sách các dòng yêu thích của khách này
            var listYeuThich = db.YeuThiches.Where(n => n.MaKH == kh.MaKH).ToList();

            return View(listYeuThich);
        }
        // Action: Khách hàng tự hủy đơn
        public ActionResult HuyDonHang(int id)
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap");

            // 1. Tìm đơn hàng chính chủ
            KhachHang kh = (KhachHang)Session["TaiKhoan"];
            var donHang = db.DonHangs.SingleOrDefault(n => n.MaDH == id && n.MaKH == kh.MaKH);

            if (donHang != null)
            {
                // 2. Kiểm tra điều kiện hủy
                // Chỉ cho hủy khi trạng thái là "Chờ xác nhận" hoặc "Đang xử lý"
                // Nếu đã "Đang giao" hoặc "Đã giao" thì không cho hủy
                if (donHang.TrangThai == "Chờ xác nhận")
                {
                    donHang.TrangThai = "Đã hủy"; // Cập nhật trạng thái
                    db.SaveChanges();
                    TempData["ThongBao"] = "✅ Đã hủy đơn hàng #" + id + " thành công.";
                }
                else
                {
                    TempData["Loi"] = "❌ Không thể hủy đơn hàng này vì đang được vận chuyển!";
                }
            }

            // Quay lại trang lịch sử
            return RedirectToAction("LichSuDonHang");
        }
    }
}