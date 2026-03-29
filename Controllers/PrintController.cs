using System.Net.Sockets;
using System.Text;
using System.Web.Mvc;

public class PrintController : Controller
{
    [HttpPost]
    public ActionResult SendZpl(string printerIp, string barcode)
    {
        if (string.IsNullOrEmpty(printerIp) || string.IsNullOrEmpty(barcode))
            return new HttpStatusCodeResult(400, "Thiếu dữ liệu");

        // Chuỗi ZPL
        string zpl = $@"
^XA
^FO50,20^BY2
^BCN,100,Y,N,N
^FD{barcode}^FS
^XZ";

        try
        {
            // Mở kết nối TCP đến máy in Zebra cổng 9100
            using (var client = new TcpClient(printerIp, 9100))
            using (var stream = client.GetStream())
            {
                byte[] data = Encoding.UTF8.GetBytes(zpl);
                stream.Write(data, 0, data.Length);
            }

            return Json(new { ok = true, message = "Gửi lệnh in thành công" });
        }
        catch (System.Exception ex)
        {
            return Json(new { ok = false, message = ex.Message });
        }
    }
}
