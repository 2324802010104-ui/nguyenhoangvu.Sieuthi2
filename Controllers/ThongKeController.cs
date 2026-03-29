using System;
using System.Linq;
using System.Web.Mvc;
using nguyenhoangvu.Sieuthi.Models;
using OfficeOpenXml;
using System.IO;

namespace nguyenhoangvu.Sieuthi.Controllers
{
    public class ThongKeController : Controller
    {
        MiniMartDBEntities2 db = new MiniMartDBEntities2();

        // 1. TRANG THỐNG KÊ
        public ActionResult Index(string tuNgay, string denNgay)
        {
            if (Session["Admin"] == null) return RedirectToAction("DangNhap", "KhachHang");

            DateTime dtTuNgay = DateTime.Now.AddDays(-30);
            DateTime dtDenNgay = DateTime.Now;

            if (!string.IsNullOrEmpty(tuNgay)) dtTuNgay = DateTime.Parse(tuNgay);
            if (!string.IsNullOrEmpty(denNgay)) dtDenNgay = DateTime.Parse(denNgay);

            DateTime dtDenNgayCuoi = dtDenNgay.AddDays(1);

            // Lưu ý: Kiểm tra db.DonHang hay db.DonHangs nhé
            var listDonHang = db.DonHangs
                .Where(n => n.NgayDat >= dtTuNgay && n.NgayDat < dtDenNgayCuoi)
                .OrderByDescending(n => n.NgayDat)
                .ToList();

            ViewBag.TongDoanhThu = listDonHang.Sum(n => n.TongTien);
            ViewBag.SoDonHang = listDonHang.Count;
            ViewBag.TuNgay = dtTuNgay.ToString("yyyy-MM-dd");
            ViewBag.DenNgay = dtDenNgay.ToString("yyyy-MM-dd");

            return View(listDonHang);
        }

        // 2. XUẤT FILE EXCEL (Bản 4.5.3.3)
        public ActionResult XuatExcel(string tuNgay, string denNgay)
        {
            DateTime dtTuNgay = DateTime.Parse(tuNgay);
            DateTime dtDenNgay = DateTime.Parse(denNgay).AddDays(1);

            var listDonHang = db.DonHangs
                .Where(n => n.NgayDat >= dtTuNgay && n.NgayDat < dtDenNgay)
                .OrderByDescending(n => n.NgayDat)
                .ToList();

            // --- BẢN CŨ KHÔNG CẦN DÒNG LICENSE NỮA ---
            ExcelPackage ep = new ExcelPackage();
            ExcelWorksheet sheet = ep.Workbook.Worksheets.Add("BaoCaoDoanhThu");

            sheet.Cells["A1"].Value = "STT";
            sheet.Cells["B1"].Value = "Mã Đơn";
            sheet.Cells["C1"].Value = "Khách Hàng";
            sheet.Cells["D1"].Value = "Ngày Đặt";
            sheet.Cells["E1"].Value = "Tổng Tiền";
            sheet.Cells["F1"].Value = "Trạng Thái";

            int row = 2;
            int stt = 1;
            foreach (var item in listDonHang)
            {
                sheet.Cells[string.Format("A{0}", row)].Value = stt;
                sheet.Cells[string.Format("B{0}", row)].Value = item.MaDH;
                sheet.Cells[string.Format("C{0}", row)].Value = item.KhachHang.HoTen;
                sheet.Cells[string.Format("D{0}", row)].Value = item.NgayDat.Value.ToString("dd/MM/yyyy");
                sheet.Cells[string.Format("E{0}", row)].Value = item.TongTien;
                sheet.Cells[string.Format("F{0}", row)].Value = item.TrangThai;
                row++;
                stt++;
            }

            sheet.Cells["A1:F1"].Style.Font.Bold = true;
            sheet.Cells.AutoFitColumns();

            var stream = new MemoryStream();
            ep.SaveAs(stream);
            string fileName = "BaoCao_" + DateTime.Now.ToString("ddMMyyyy_HHmm") + ".xlsx";

            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}