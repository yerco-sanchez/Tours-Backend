using Aplication.DTOs.Services;
using Aplication.DTOs.ServicesManagment;
using Aplication.Interfaces.UnitsOfWork;
using Aplication.Mappers;
using Aplication.ServicesInterfaces;
using Aplication.Validators;
using Domain.Entities.ActionResponse;
using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.PersonalData;
using Domain.Interfaces.Repositories.ServicesData;
using Domain.Interfaces.Repositories.Suppliers;

namespace Aplication.UsesCases.ServicesManagement;

public class CreateReviewUseCase
{
    private readonly IPersonRepository _personRepository;
    private readonly ITourServiceRepository _serviceRepo;
    private readonly IReviewRepository _reviewRepository;
    private readonly IDbContextUnitOfWork _contextUnitOfWork;

    public CreateReviewUseCase(
        IPersonRepository personRepository,
        ITourServiceRepository serviceRepo,
        IReviewRepository reviewRepository,
        IDbContextUnitOfWork contextUnitOfWork)
    {
        _personRepository = personRepository;
        _serviceRepo = serviceRepo;
        _reviewRepository = reviewRepository;
        _contextUnitOfWork = contextUnitOfWork;
    }

    public async Task<ActionResponse<Review>> ExecuteAsync(ReviewPostDto dto, string? personId)
    {
        if (personId == null)
            return new ActionResponse<Review>
            {
                WasSuccessful = false,
                Message = "Este registro necesita un identificador de persona.",
                ResultCode = ResultCode.InputError
            };

        var personIdValidation = await personId.IdValidator(_personRepository);

        if (!personIdValidation.WasSuccessful)
            return personIdValidation.ChangeNullActionResponseType<Guid, Review>();


        var existingService = await dto.TourServiceId.GetIdValidatedEntity(_serviceRepo);

        if (!existingService.WasSuccessful)
            return existingService.ChangeNullActionResponseType<TourService, Review>();


        var review = dto.ToReview(personIdValidation.Result);

        var modelValidation = review.TryValidateModel();

        if (!modelValidation.WasSuccessful)
            return modelValidation;


        await _contextUnitOfWork.BeginTransactionAsync();

        try
            {
            var createReviewResult = await _reviewRepository.AddAsync(review);
            if (!createReviewResult.WasSuccessful)
            {
                await _contextUnitOfWork.RollbackAsync();
                return new ActionResponse<Review>
                {
                    WasSuccessful = false,
                    Message = createReviewResult.Message,
                    ResultCode = createReviewResult.ResultCode
                };
            }

            await _contextUnitOfWork.CommitAsync();

            return new ActionResponse<Review>
            {
                WasSuccessful = true,
                Message = "Reseña registrada correctamente",
                Result = createReviewResult.Result,
                ResultCode = ResultCode.Ok
            };
        }
        catch (Exception ex)
        {
            await _contextUnitOfWork.RollbackAsync();
            return new ActionResponse<Review>
            {
                WasSuccessful = false,
                Message = "Error inesperado: " + ex.Message,
                ResultCode = ResultCode.DatabaseError
            };
        }
    }
}