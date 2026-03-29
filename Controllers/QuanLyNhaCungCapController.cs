using System;
using System.Linq;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class QuanLyNhaCungCapController : Controller
    {
        MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // 1. XEM DANH SÁCH
        public ActionResult Index()
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");
            var listNCC = db.NhaCungCaps.OrderByDescending(n => n.MaNCC).ToList();
            return View(listNCC);
        }

        // 2. THÊM MỚI (Giao diện)
        [HttpGet]
        public ActionResult TaoMoi()
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");
            return View();
        }

        // 3. THÊM MỚI (Xử lý lưu)
        [HttpPost]
        public ActionResult TaoMoi(NhaCungCap ncc)
        {
            if (ModelState.IsValid)
            {
                db.NhaCungCaps.Add(ncc);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(ncc);
        }

        // 4. XÓA NHÀ CUNG CẤP
        public ActionResult Xoa(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");

            var ncc = db.NhaCungCaps.Find(id);
            if (ncc != null)
            {
                // (Tùy chọn) Kiểm tra xem NCC này có hàng hóa nào chưa trước khi xóa
                // Nếu chưa ràng buộc khóa ngoại thì xóa thoải mái
                db.NhaCungCaps.Remove(ncc);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}