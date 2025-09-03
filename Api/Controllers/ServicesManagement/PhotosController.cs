using Aplication.DTOs.Services;
using Aplication.DTOs.ServicesManagment;
using Aplication.UsesCases.ServicesManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers.ServicesManagement;


[ApiController]
[Route("Api/[controller]")]
public class PhotosController : ControllerBase
{
    private readonly GetPhotosOfServiceUseCase _getPhotosOfServiceUseCase;
    private readonly CreatePhotoUseCase _createPhotoUseCase;
    private readonly DeletePhotoUseCase _deletePhotoUseCase;
    private readonly UpdatePhotoUseCase _UpdatePhotoUseCase;

    public PhotosController(
        GetPhotosOfServiceUseCase getPhotosOfServiceUseCase,
        CreatePhotoUseCase createPhotoUseCase,
        DeletePhotoUseCase deletePhotoUseCase,
        UpdatePhotoUseCase UpdatePhotoUseCase)
    {
        _getPhotosOfServiceUseCase = getPhotosOfServiceUseCase;
        _createPhotoUseCase = createPhotoUseCase;
        _deletePhotoUseCase = deletePhotoUseCase;
        _UpdatePhotoUseCase = UpdatePhotoUseCase;
    }

    [HttpPost("{serviceId:guid}")]
    [Consumes("multipart/form-data")]

    public async Task<IActionResult> RegisterNewPhoto([FromForm]CreatePhotoDto dto, Guid serviceId)
    {
        var personId = User.FindFirstValue("PersonId");

        var result = await _createPhotoUseCase.ExecuteAsync(dto, serviceId, personId);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    [HttpGet("{serviceId:guid}")]
    public async Task<IActionResult> GetAllPhotos(Guid serviceId)
    {
        var personId = User.FindFirstValue("PersonId");

        var result = await _getPhotosOfServiceUseCase.ExecuteAsync(serviceId, personId);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }

    //[HttpGet("/{serviceId:guid}/{photoId:guid}")]
    //public async Task<IActionResult> GetManagedServices()
    //{
    //    var personId = User.FindFirstValue("PersonId");

    //    var result = await _getServicesUseCase.ExecuteAsync();

    //    if (!result.WasSuccessful)
    //        return BadRequest(result.Message);

    //    return Ok();
    //}

    [HttpDelete("{serviceId:guid}/{photoId:guid}")]
    public async Task<IActionResult> DeleteService(Guid serviceId, Guid photoId)
    {
        var personId = User.FindFirstValue("PersonId");

        var result = await _deletePhotoUseCase.ExecuteAsync(photoId, serviceId, personId);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result!);
    }

    [HttpPut("{serviceId:guid}")]
    public async Task<IActionResult> UpdateService(PhotoPutDto dto, Guid serviceId)
    {
        var personId = User.FindFirstValue("PersonId");

        var result = await _UpdatePhotoUseCase.ExecuteAsync(dto, serviceId, personId);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result!);
    }
}
