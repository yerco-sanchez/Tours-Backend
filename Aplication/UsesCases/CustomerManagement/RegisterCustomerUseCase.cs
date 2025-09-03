
using Aplication.DTOs.CustomerManagement;
using Domain.Entities.ActionResponse;
using Domain.Entities.PersonalData;
using Domain.Interfaces.Repositories.PersonalData;

namespace Aplication.UsesCases.CustomerManagement;

public class RegisterCustomerUseCase
{
    private readonly ICustomerRepository _customerRepo;

    public RegisterCustomerUseCase(ICustomerRepository customerRepo)
    {
        _customerRepo = customerRepo;
    }

    public async Task<ActionResponse<Customer>> ExecuteAsync(RegisterCustomerDto dto)
    {
        // Crear entidad Person
        var person = new Person
        {
            Id = Guid.NewGuid(),
            IdentificationDocument = dto.IdentificationDocument,
            FirstNames = dto.FirstNames,
            PaternalLastName = dto.PaternalLastName,
            MaternalLastName = dto.MaternalLastName,
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender
        };

        // Crear Customer
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            PersonId = person.Id,
            Person = person,
            Remarks = dto.Remarks
        };

        var result = await _customerRepo.AddAsync(customer);

        return result;
    }
}
