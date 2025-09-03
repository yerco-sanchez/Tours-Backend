using Azure.Core;
using Domain.Interfaces.Repositories.UserData;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.UserData;

[ApiController]
[Route("api/[controller]")]
public class FilesController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    private readonly IUserRepository repository;

    public FilesController(IWebHostEnvironment env, IUserRepository repository)
    {
        _env = env;
        this.repository = repository;
    }
    
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(repository.GetAsync().Result);
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No se envió ningún archivo.");

        var imagesFolder = Path.Combine(_env.WebRootPath, "uploads");
        if (!Directory.Exists(imagesFolder))
            Directory.CreateDirectory(imagesFolder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(imagesFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var fileUrl = $"{Request.Scheme}://{Request.Host}/uploads/{fileName}";

        return Ok(new { Url = fileUrl });
    }
}
