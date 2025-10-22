namespace PixelQR.Models
{
    public class QrCodeReturn
    {
        public bool Sucesso { get; set; } = true;
        public string? Mensagem { get; set; }
        public byte[]? QrCodeImage { get; set; }

        public string Base64Image
        {
            get
            {
                // Se QrCodeImage não for nulo, converte para Base64
                // Senão, retorna uma string vazia.
                return QrCodeImage != null
                    ? $"data:image/png;base64,{Convert.ToBase64String(QrCodeImage)}"
                    : string.Empty;
            }
        }
    }
}
