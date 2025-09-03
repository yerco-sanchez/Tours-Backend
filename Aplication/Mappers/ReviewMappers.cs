using Aplication.DTOs.Services;
using Aplication.DTOs.ServicesManagment;
using Domain.Entities.ServicesData;

namespace Aplication.Mappers;

public static class ReviewMappers
{
    public static ReviewBasicDataDto ToReviewBasicDataDto(this Review review)
    {
        return new ReviewBasicDataDto
        {
            Comment = review.Comment,
            Rating = review.Rating,
            PersonId = review.PersonId,
            ReviewDate = review.ReviewDate,
            PersonFullName = review.Person != null ? review.Person.FirstNames : "ErrorMappingDto",
        };
    }

    public static Review ToReview(this ReviewPostDto dto , Guid personId)
    {
        return new Review
        {
            PersonId = personId,
            TourServiceId = dto.TourServiceId,
            Rating = dto.Rating,
            Comment = dto.Comment
        };
    }

}
