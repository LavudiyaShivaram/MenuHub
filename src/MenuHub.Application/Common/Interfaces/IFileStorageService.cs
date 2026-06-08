namespace MenuHub.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task<Stream?> OpenReadAsync(string storedPath, CancellationToken cancellationToken = default);
    Task DeleteAsync(string storedPath, CancellationToken cancellationToken = default);
}
