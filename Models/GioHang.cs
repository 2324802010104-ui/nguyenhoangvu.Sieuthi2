using System;
using System.Linq;

// QUAN TRỌNG: Namespace phải trùng với lỗi đang báo
namespace nguyenhoangvu.Sieuthi.Models
{
    public class GioHang
    {
        // Khởi tạo DB
        MiniMartDBEntities2  db = new MiniMartDBEntities2();

        public int iMaSP { get; set; }
        public string sTenSP { get; set; }
        public string sAnh { get; set; }
        public double dDonGia { get; set; }
        public int iSoLuong { get; set; }

        public double dThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }

        // Constructor
        public GioHang(int MaSP)
        {
            iMaSP = MaSP;
            // Tìm sản phẩm trong DB
            SanPham sp = db.SanPhams.Single(n => n.MaSP == iMaSP);
            sTenSP = sp.TenSP;
            sAnh = sp.HinhAnh;
            dDonGia = double.Parse(sp.GiaBan.ToString());
            iSoLuong = 1;
        }
    }
}