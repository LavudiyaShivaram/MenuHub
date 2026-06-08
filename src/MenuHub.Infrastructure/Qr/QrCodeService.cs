using MenuHub.Application.Common.Interfaces;
using QRCoder;

namespace MenuHub.Infrastructure.Qr;

public sealed class QrCodeService : IQrCodeService
{
    public byte[] GeneratePng(string payload)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        using var qr = new PngByteQRCode(data);
        return qr.GetGraphic(20);
    }
}
