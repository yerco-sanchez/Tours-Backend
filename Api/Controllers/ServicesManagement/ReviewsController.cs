using Api.Controllers.Generics;
using Aplication.DTOs.Services;
using Aplication.DTOs.ServicesManagment;
using Aplication.Mappers;
using Aplication.UsesCases.ServicesManagement;
using Azure.Core;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.ServicesData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Api.Controllers.ServicesManagement;

[ApiController]
[Route("Api/[controller]")]
public class ReviewsController : BasicController<Review>
{
    private readonly CreateReviewUseCase _createReviewUseCase;

    public ReviewsController(IReviewRepository repository, CreateReviewUseCase createReviewUseCase) : base(repository)
    {
        _createReviewUseCase = createReviewUseCase;
    }

    [HttpPost("NewReview")]
    [Authorize(Roles = "Cliente")]
    public async Task<IActionResult> PostAsync(ReviewPostDto reviewPostDto)
    {
        var personId = User.FindFirstValue("PersonId");

        var result = await _createReviewUseCase.ExecuteAsync(reviewPostDto, personId);

        if (!result.WasSuccessful)
            return BadRequest(result.Message);

        return Ok(result.Result);
    }
}