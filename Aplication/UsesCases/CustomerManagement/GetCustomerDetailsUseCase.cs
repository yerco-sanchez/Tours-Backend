
using Aplication.DTOs.CustomerManagement;
using Domain.Entities.ActionResponse;
using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.PersonalData;

namespace Aplication.UsesCases.CustomerManagement;

public class GetCustomerDetailsUseCase
{
    private readonly ICustomerRepository _customerRepo;

    public GetCustomerDetailsUseCase(ICustomerRepository customerRepo)
    {
        _customerRepo = customerRepo;
    }

    public async Task<ActionResponse<Customer>> ExecuteAsync(GetCustomerDetailsDto dto)
    {
        var customerResponse = await _customerRepo.GetAsync(dto.CustomerId);

        if (!customerResponse.WasSuccessful || customerResponse.Result == null)
        {
            return new ActionResponse<Customer>
            {
                WasSuccessful = false,
                Message = "Cliente no encontrado",
                ResultCode = ResultCode.NotFound
            };
        }

        return customerResponse;
    }
}
