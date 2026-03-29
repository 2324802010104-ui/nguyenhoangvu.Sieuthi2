using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using nguyenhoangvu.Sieuthi.Models;
using PagedList;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class QuanLySanPhamController : Controller
    {
        MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // 1. DANH SÁCH SẢN PHẨM
        public ActionResult Index(int? page)
        {
            if (Session["Admin"] == null)
                return RedirectToAction("DangNhap", "KhachHang");

            int pageSize = 10;
            int pageNumber = (page ?? 1);

            var list = db.SanPhams
                .OrderByDescending(n => n.MaSP)
                .ToPagedList(pageNumber, pageSize);

            return View(list);
        }

        // 2. THÊM MỚI (GET)
        [HttpGet]
        public ActionResult TaoMoi()
        {
            ViewBag.MaDM = new SelectList(db.DanhMucs.OrderBy(n => n.TenDM),
                                          "MaDM", "TenDM");
            return View();
        }

        // 3. THÊM MỚI (POST)
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult TaoMoi(SanPham sp, HttpPostedFileBase fileUpload)
        {
            ViewBag.MaDM = new SelectList(db.DanhMucs.OrderBy(n => n.TenDM),
                                          "MaDM", "TenDM");

            if (fileUpload == null)
            {
                ViewBag.ThongBao = "Vui lòng chọn ảnh sản phẩm";
                return View(sp);
            }

            if (ModelState.IsValid)
            {
                string fileName = Path.GetFileName(fileUpload.FileName);
                string path = Path.Combine(Server.MapPath("~/Images"), fileName);

                // Xử lý trùng tên → auto rename
                if (System.IO.File.Exists(path))
                {
                    string ext = Path.GetExtension(fileName);
                    fileName = Path.GetFileNameWithoutExtension(fileName)
                                + "_" + DateTime.Now.Ticks + ext;
                    path = Path.Combine(Server.MapPath("~/Images"), fileName);
                }

                fileUpload.SaveAs(path);
                sp.HinhAnh = "/Images/" + fileName;
                sp.NgayCapNhat = DateTime.Now;

                db.SanPhams.Add(sp);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(sp);
        }

        // 4. SỬA (GET)
        [HttpGet]
        public ActionResult Sua(int id)
        {
            var sp = db.SanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sp == null) return HttpNotFound();

            ViewBag.MaDM = new SelectList(db.DanhMucs.OrderBy(n => n.TenDM),
                                          "MaDM", "TenDM", sp.MaDM);

            return View(sp);
        }

        // 5. SỬA (POST)
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Sua(SanPham sp, HttpPostedFileBase fileUpload)
        {
            ViewBag.MaDM = new SelectList(db.DanhMucs.OrderBy(n => n.TenDM),
                                          "MaDM", "TenDM", sp.MaDM);

            var spUpdate = db.SanPhams.SingleOrDefault(n => n.MaSP == sp.MaSP);
            if (spUpdate == null) return HttpNotFound();

            if (ModelState.IsValid)
            {
                // Update các trường chữ
                spUpdate.TenSP = sp.TenSP;
                spUpdate.GiaBan = sp.GiaBan;
                spUpdate.SoLuongTon = sp.SoLuongTon;
                spUpdate.MoTa = sp.MoTa;
                spUpdate.MaDM = sp.MaDM;
                spUpdate.NgayCapNhat = DateTime.Now;

                // Xử lý upload ảnh mới
                if (fileUpload != null && fileUpload.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(fileUpload.FileName);
                    string path = Path.Combine(Server.MapPath("~/Images"), fileName);

                    // Tránh trùng file
                    if (System.IO.File.Exists(path))
                    {
                        string ext = Path.GetExtension(fileName);
                        fileName = Path.GetFileNameWithoutExtension(fileName)
                                    + "_" + DateTime.Now.Ticks + ext;
                        path = Path.Combine(Server.MapPath("~/Images"), fileName);
                    }

                    // Xóa ảnh cũ (nếu có)
                    if (!string.IsNullOrEmpty(spUpdate.HinhAnh))
                    {
                        string oldPath = Server.MapPath(spUpdate.HinhAnh);
                        if (System.IO.File.Exists(oldPath))
                            System.IO.File.Delete(oldPath);
                    }

                    // Lưu ảnh mới
                    fileUpload.SaveAs(path);
                    spUpdate.HinhAnh = "/Images/" + fileName;
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(sp);
        }

        // 6. XÓA SẢN PHẨM
        public ActionResult Xoa(int id)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null) return HttpNotFound();

            // Xóa ảnh trong thư mục
            if (!string.IsNullOrEmpty(sp.HinhAnh))
            {
                string imgPath = Server.MapPath(sp.HinhAnh);
                if (System.IO.File.Exists(imgPath))
                    System.IO.File.Delete(imgPath);
            }

            db.SanPhams.Remove(sp);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
