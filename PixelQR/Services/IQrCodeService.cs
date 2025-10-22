using PixelQR.Models;

namespace PixelQR.Services
{
    public interface IQrCodeService
    {
        QrCodeReturn GerarQrCode(QrCodeOptions options);
    }
}
