using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using MenuHub.Application.Common.Interfaces;

namespace MenuHub.Infrastructure.Files;

public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    public LocalFileStorageService(IWebHostEnvironment environment, IConfiguration configuration)
    {
        var relativeRoot = configuration["Storage:LocalRoot"] ?? "uploads";
        _rootPath = Path.Combine(environment.ContentRootPath, relativeRoot);
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName);
        var safeName = $"{Guid.NewGuid():N}{extension}";
        var absolutePath = Path.Combine(_rootPath, safeName);

        await using var output = File.Create(absolutePath);
        await fileStream.CopyToAsync(output, cancellationToken);
        return Path.Combine("uploads", safeName).Replace('\\', '/');
    }

    public Task<Stream?> OpenReadAsync(string storedPath, CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(storedPath);
        var absolutePath = Path.Combine(_rootPath, fileName);
        Stream? stream = File.Exists(absolutePath) ? File.OpenRead(absolutePath) : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storedPath, CancellationToken cancellationToken = default)
    {
        var fileName = Path.GetFileName(storedPath);
        var absolutePath = Path.Combine(_rootPath, fileName);
        if (File.Exists(absolutePath))
        {
            File.Delete(absolutePath);
        }

        return Task.CompletedTask;
    }
}
