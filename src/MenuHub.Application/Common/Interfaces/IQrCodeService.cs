namespace MenuHub.Application.Common.Interfaces;

public interface IQrCodeService
{
    byte[] GeneratePng(string payload);
}
