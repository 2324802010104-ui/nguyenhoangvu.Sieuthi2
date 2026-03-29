using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;
using PagedList;
namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class SieuThiController : Controller
    {
        private MiniMartDBEntities2  data = new MiniMartDBEntities2();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult GioiThieu()
        {
            return View();
        }


        public ActionResult BanChay()
        {
            var listBanChay = data.SanPhams.Take(8).ToList();

            return View(listBanChay);
        }

        public ActionResult KhuyenMai()
        {
            return View();
        }

        public ActionResult TinTuc()
        {
            return View();
        }

        public ActionResult LienHe()
        {
            return View();
        }



        public ActionResult SanPham(int? id, int? page)
        {
            // 1. Kiểm tra ID danh mục
            if (id == null)
            {
                return RedirectToAction("Index", "SieuThi");
            }

            // 2. Cấu hình phân trang
            int pageSize = 8;
            int pageNumber = (page ?? 1);

            var listSP = data.SanPhams.Where(n => n.MaDM == id).OrderBy(n => n.GiaBan).ToList();

            
            if (Session["TaiKhoan"] != null)
            {
                
                var kh = (nguyenhoangvu.Sieuthi.Models.KhachHang)Session["TaiKhoan"];

                foreach (var item in listSP)
                {
                    
                    var giaRieng = data.GiaRiengs.SingleOrDefault(n => n.MaKH == kh.MaKH && n.MaSP == item.MaSP);

                    if (giaRieng != null && giaRieng.GiaBanRieng != null)
                    {
                       
                        item.GiaBan = giaRieng.GiaBanRieng;
                    }
                }
            }
           
            var dm = data.DanhMucs.Find(id);
            if (dm != null)
            {
                ViewBag.TenDanhMuc = dm.TenDM;
                ViewBag.IdDanhMuc = id;
            }

            return View(listSP.ToPagedList(pageNumber, pageSize));
        }

        public ActionResult ChiTiet(int id)
        {
            var sp = data.SanPhams.Find(id);
            if (sp == null) return HttpNotFound();

            
            sp.GiaBan = LayGiaBanThucTe(id);
            
            return View(sp);
        }

        public ActionResult TimKiem(string sTuKhoa, int? page)
        {
            // Nếu từ khóa rỗng thì về trang chủ
            if (string.IsNullOrEmpty(sTuKhoa))
            {
                return RedirectToAction("Index");
            }

            // Phân trang
            int pageSize = 8;
            int pageNumber = (page ?? 1);

            // Tìm kiếm theo tên sản phẩm (gần đúng)
            var listSP = data.SanPhams.Where(n => n.TenSP.Contains(sTuKhoa)).OrderBy(n => n.TenSP).ToList();

            // Tái sử dụng View "SanPham" để hiển thị kết quả
            ViewBag.TenDanhMuc = "Kết quả tìm kiếm: " + sTuKhoa;
            return View("SanPham", listSP.ToPagedList(pageNumber, pageSize));
        }

        // HÀM HỖ TRỢ: Lấy giá bán (Ưu tiên giá riêng nếu có)
        public decimal LayGiaBanThucTe(int iMaSP)
        {
            // 1. Lấy giá gốc mặc định
            var sp = data.SanPhams.Find(iMaSP);
            decimal giaBan = sp.GiaBan ?? 0;

            // 2. Kiểm tra xem khách đã đăng nhập chưa?
            if (Session["TaiKhoan"] != null)
            {
                KhachHang kh = (KhachHang)Session["TaiKhoan"];

                // 3. Tìm trong bảng GiaRieng xem có giá đặc biệt không
                var giaRieng = data.GiaRiengs.SingleOrDefault(n => n.MaKH == kh.MaKH && n.MaSP == iMaSP);

                if (giaRieng != null && giaRieng.GiaBanRieng != null)
                {
                    return (decimal)giaRieng.GiaBanRieng; // Trả về giá riêng
                }
            }

            return giaBan; // Trả về giá gốc
        }
    }
}