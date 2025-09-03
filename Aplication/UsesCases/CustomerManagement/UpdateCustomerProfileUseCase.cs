
using Aplication.DTOs.CustomerManagement;
using Domain.Entities.ActionResponse;
using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.PersonalData;

namespace Aplication.UsesCases.CustomerManagement;

public class UpdateCustomerProfileUseCase
{
    private readonly ICustomerRepository _customerRepo;

    public UpdateCustomerProfileUseCase(ICustomerRepository customerRepo)
    {
        _customerRepo = customerRepo;
    }

    public async Task<ActionResponse<Customer>> ExecuteAsync(UpdateCustomerProfileDto dto)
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

        var customer = customerResponse.Result;
        var person = customer.Person;

        if (!string.IsNullOrEmpty(dto.FirstNames)) person.FirstNames = dto.FirstNames;
        if (!string.IsNullOrEmpty(dto.PaternalLastName)) person.PaternalLastName = dto.PaternalLastName;
        if (!string.IsNullOrEmpty(dto.MaternalLastName)) person.MaternalLastName = dto.MaternalLastName;
        if (dto.DateOfBirth.HasValue) person.DateOfBirth = dto.DateOfBirth.Value;
        if (!string.IsNullOrEmpty(dto.Gender)) person.Gender = dto.Gender;

        if (!string.IsNullOrEmpty(dto.Remarks)) customer.Remarks = dto.Remarks;

        var updateResult = await _customerRepo.UpdateAsync(customer);
        return updateResult;
    }
}
