using PixelQR.Models;

using QRCoder;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace PixelQR.Services
{
    public class QrCodeService : IQrCodeService
    {
        public QrCodeReturn GerarQrCode(QrCodeOptions options)
        {
            QrCodeReturn qrCodeReturn = new QrCodeReturn();

            if (string.IsNullOrEmpty(options.Texto))
            {
                qrCodeReturn.Sucesso = false;
                qrCodeReturn.Mensagem = "O texto é um campo obrigatório.";
                return qrCodeReturn;
            }

            try
            {
                var eccLevel = (options.Logo == null || options.Logo.Length == 0)
                    ? QRCodeGenerator.ECCLevel.Q
                    : QRCodeGenerator.ECCLevel.H;

                QRCodeData qrCodeData;
                using (var qrGenerator = new QRCodeGenerator())
                {
                    qrCodeData = qrGenerator.CreateQrCode(options.Texto, eccLevel);
                }

                int pixelPerModule = 20;
                var moduleMatrix = qrCodeData.ModuleMatrix;
                int qrCodeSize = moduleMatrix.Count * pixelPerModule;

                var corFundo = Color.Parse(options.CorFundo);
                var corModulos = Color.Parse(options.CorModulos);
                var brushModulos = Brushes.Solid(corModulos);

                string estilo = options.Estilo.ToString().ToLowerInvariant();

                using (var canvas = new Image<Rgba32>(qrCodeSize, qrCodeSize, corFundo))
                {
                    float overlap = Math.Max(1f, pixelPerModule * 0.08f);

                    canvas.Mutate(async ctx =>
                    {
                        for (int x = 0; x < moduleMatrix.Count; x++)
                        {
                            for (int y = 0; y < moduleMatrix.Count; y++)
                            {
                                if (!moduleMatrix[x][y])
                                    continue;

                                float xPos = x * pixelPerModule;
                                float yPos = y * pixelPerModule;
                                float radius = pixelPerModule / 2f;
                                float centerX = xPos + radius;
                                float centerY = yPos + radius;

                                switch (estilo)
                                {
                                    case "ponto":
                                        ctx.Fill(brushModulos, new EllipsePolygon(centerX, centerY, radius));
                                        break;
                                    case "arredondado":
                                        ctx.Fill(brushModulos, new EllipsePolygon(centerX, centerY, radius));

                                        if (x + 1 < moduleMatrix.Count && moduleMatrix[x + 1][y])
                                        {
                                            var rectRight = new RectangleF(centerX - overlap / 2f, yPos, pixelPerModule + overlap, pixelPerModule);
                                            ctx.Fill(brushModulos, rectRight);
                                        }

                                        if (y + 1 < moduleMatrix.Count && moduleMatrix[x][y + 1])
                                        {
                                            var rectDown = new RectangleF(xPos, centerY - overlap / 2f, pixelPerModule, pixelPerModule + overlap);
                                            ctx.Fill(brushModulos, rectDown);
                                        }
                                        break;
                                    case "quadrado":
                                    default:
                                        ctx.Fill(brushModulos, new RectangleF(xPos, yPos, pixelPerModule, pixelPerModule));
                                        break;
                                }
                            }
                        }

                        if (options.Logo != null && options.Logo.Length > 0)
                        {
                            using (var logoStream = new MemoryStream(options.Logo))
                            using (Image logoImage = await Image.LoadAsync(logoStream))
                            {
                                int logoSize = canvas.Width / 4;
                                logoImage.Mutate(x => x.Resize(logoSize, logoSize));

                                int logoXPos = (canvas.Width - logoImage.Width) / 2;
                                int logoYPos = (canvas.Height - logoImage.Height) / 2;

                                int padding = logoSize / 10;

                                RectangleF backgroundArea = new RectangleF(
                                    logoXPos - padding,
                                    logoYPos - padding,
                                    logoImage.Width + (padding * 2),
                                    logoImage.Height + (padding * 2)
                                );

                                canvas.Mutate(x => x.Fill(corFundo, backgroundArea));
                                canvas.Mutate(x => x.DrawImage(logoImage, new Point(logoXPos, logoYPos), 1f));
                            }
                        }

                        using (var ms = new MemoryStream())
                        {
                            canvas.SaveAsPng(ms);
                            qrCodeReturn = new QrCodeReturn()
                            {
                                Mensagem = "Geração de Qr Code OK.",
                                QrCodeImage = ms.ToArray(),
                            };
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                qrCodeReturn.Sucesso = false;
                qrCodeReturn.Mensagem = $"Erro ao gerar o QR Code: {ex.Message}";
            }

            return qrCodeReturn;
        }
    }
}
