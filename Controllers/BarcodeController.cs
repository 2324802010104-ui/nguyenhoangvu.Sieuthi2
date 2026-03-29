using System.Drawing.Imaging;
using System.IO;
using System.Web.Mvc;
using ZXing;
using ZXing.Common;

public class BarcodeController : Controller
{
    // URL ví dụ: /Barcode/Generate?data=123456
    public ActionResult Generate(string data)
    {
        if (string.IsNullOrEmpty(data)) return new HttpStatusCodeResult(400);

        var writer = new BarcodeWriter
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions { Width = 300, Height = 100 }
        };

        using (var bitmap = writer.Write(data))
        using (var ms = new MemoryStream())
        {
            bitmap.Save(ms, ImageFormat.Png);
            return File(ms.ToArray(), "image/png");
        }
    }
}
