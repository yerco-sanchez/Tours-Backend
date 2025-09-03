using Aplication.DTOs.ServicesManagment;
using Domain.Entities.SuppliersData;

namespace Aplication.Mappers;

public static class SuplierContactMappers
{
    public static ServiceContactGetDto ToServiceContactDto(this SupplierContact supplierContact)
    {
        var person = supplierContact.Person;
        var Emaill = person.Emails.Where(e => e.IsActive == true).ToList();
        var Phones = person.Phones.Where(p => p.IsActive == true).ToList();

        return new ServiceContactGetDto()
        {
            FullName = person.FullName,
            Email = Emaill.Count > 0 ? Emaill[0].EmailAddress : "",
            Phone = Phones.Count > 0 ? Phones[0].PhoneNumber : "",
            PersonId = person.Id,
            Position = supplierContact.Position
        };
    }
}
