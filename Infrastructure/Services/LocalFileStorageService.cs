using Aplication.ServicesInterfaces;
using Azure.Core;
using Domain.Entities.ActionResponse;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootPath;

    private readonly IHttpContextAccessor _httpContextAccessor;

    public LocalFileStorageService(IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
        _rootPath = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(_rootPath);
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string fileName)
    {
        var filePath = Path.Combine(_rootPath, fileName);
        using var stream = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(stream);
        return filePath;
    }

    public async Task<ActionResponse<string>> SaveFileAsync(IFormFile file)
    {
        try
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(_rootPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return new ActionResponse<string>
            {
                WasSuccessful = true,
                ResultCode = ResultCode.Ok,
                Result = fileName,
            };
        }
        catch (Exception ex)
        {

            return new ActionResponse<string>
            {
                WasSuccessful = false,
                ResultCode = ResultCode.Ok,
                Result = ex.Message 
            };
        }
    }

    public Task DeleteFileAsync(string filePath)
    {
        if (File.Exists(filePath))
            File.Delete(filePath);
        return Task.CompletedTask;
    }

    public Task<Stream> GetFileAsync(string filePath)
    {
        var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        return Task.FromResult<Stream>(stream);
    }


    public string BuildFileUrl(string fileName)
    {
        var request = _httpContextAccessor.HttpContext?.Request;
        return $"{request?.Scheme}://{request?.Host}/uploads/{fileName}";
    }
}
