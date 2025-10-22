using PixelQR.Models.ENUMs;

namespace PixelQR.Models
{
    public class QrCodeOptions
    {
        public string Texto { get; set; }
        
        public string CorModulos { get; set; } = "#000000"; // Preto por padrão

        public string CorFundo { get; set; } = "#FFFFFF"; // Branco por padrão

        public EstiloQrCode Estilo { get; set; } = EstiloQrCode.Quadrado;

        public byte[]? Logo { get; set; } = null;
    }
}
