using Domain.Entities.ServicesData;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.ServicesData;
using Infrastructure.Repositories.Generics;


namespace Infrastructure.Repositories.Services;

public class ReviewRepository : BasicRepository<Review>, IReviewRepository
{
    public ReviewRepository(IGenericRepository<Review> repository) : base(repository)
    {
    }
}
