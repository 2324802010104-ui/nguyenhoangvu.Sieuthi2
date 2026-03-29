using nguyenhoangvu.Sieuthi.Models;
using System.Web.Mvc;
using System.Linq;
using System.Collections.Generic;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class TraCuuController : Controller
    {
        private MiniMartDBEntities2 db = new MiniMartDBEntities2();

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult TimKiem(string maTimKiem)
        {
            string term = maTimKiem?.Trim();

            if (string.IsNullOrWhiteSpace(term))
            {
                TempData["Loi"] = "Vui lòng nhập mã, mã vạch hoặc tên sản phẩm.";
                return RedirectToAction("Index");
            }

            return RedirectToAction("DanhSachKetQua", new { term });
        }

        public ActionResult DanhSachKetQua(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return RedirectToAction("Index");

            string termUpper = term.Trim().ToUpper();
            bool isNumeric = int.TryParse(termUpper, out int maSPValue);

            // ---- TỐI ƯU + AN TOÀN NULL ----
            var danhSachSanPham = db.SanPhams
                .Where(h =>
                    (isNumeric && h.MaSP == maSPValue) ||
                    (h.TenSP != null && h.TenSP.ToUpper().Contains(termUpper))
                )
                .ToList();

            if (danhSachSanPham.Count == 0)
            {
                TempData["Loi"] = $"Không tìm thấy sản phẩm nào khớp với '{term}'.";
                return RedirectToAction("Index");
            }

            if (danhSachSanPham.Count == 1)
            {
                return RedirectToAction("KetQua", new { id = danhSachSanPham[0].MaSP });
            }

            ViewBag.SearchTerm = term;
            return View(danhSachSanPham);
        }

        public ActionResult KetQua(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            var sanPham = db.SanPhams.Find(id);

            if (sanPham == null)
                return HttpNotFound();

            return View(sanPham);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();

            base.Dispose(disposing);
        }
        public ActionResult ChiTiet(int id)
        {
            var sp = db.SanPhams.Find(id);
            if (sp == null) return HttpNotFound();

            return View(sp);
        }

    }
}
