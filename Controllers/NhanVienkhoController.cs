using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models; // nhớ import model

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class NhanVienkhoController : Controller
    {
        private MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // GET: NhanVien
        public ActionResult Index()
        {
            
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "KhachHang");
            }

           
            var nhanVien = (nguyenhoangvu.Sieuthi.Models.NhanVien)Session["TaiKhoan"];

          
            ViewBag.TenNV = nhanVien.HoTen;

           
            var listSP = db.SanPhams.OrderBy(n => n.SoLuongTon).ToList();
            ViewBag.SanPham = listSP;

            return View();
        }

        [HttpPost]
        public ActionResult NhapHang(int maSP, int soLuong)
        {
            var sp = db.SanPhams.Find(maSP);
            if (sp != null)
            {
                sp.SoLuongTon += soLuong;
                db.SaveChanges();
                TempData["ThongBao"] = $"Nhập {soLuong} {sp.TenSP} thành công!";
            }
            else
            {
                TempData["ThongBao"] = "Sản phẩm không tồn tại!";
            }
            return RedirectToAction("Index");
        }
        public ActionResult ChiTietKho()
        {
            var sanPham = db.SanPhams.ToList(); // Lấy tất cả sản phẩm từ DB
            return View(sanPham);
        }

    }
}
