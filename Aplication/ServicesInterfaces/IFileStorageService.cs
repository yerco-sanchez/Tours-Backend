using Domain.Entities.ActionResponse;
using Microsoft.AspNetCore.Http;

namespace Aplication.ServicesInterfaces;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(Stream fileStream, string fileName);
    Task<ActionResponse<string>> SaveFileAsync(IFormFile file);
    Task DeleteFileAsync(string filePath);
    Task<Stream> GetFileAsync(string filePath);
    string BuildFileUrl(string fileName);
}