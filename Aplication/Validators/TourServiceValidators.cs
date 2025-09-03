using Domain.Constants;
using Domain.Entities.ActionResponse;
using Domain.Entities.PersonalData;
using Domain.Interfaces.Entities;
using Domain.Interfaces.Repositories.Generics;
using Domain.Interfaces.Repositories.ServicesData;
using System.Runtime.CompilerServices;

namespace Aplication.Validators;

public static class TourServiceValidators
{
    public static async Task<ActionResponse<Guid>> idManagerOfTourServiceValidator(
        this string? id,
        Guid serviceId,
        ITourServiceRepository repository,
        bool includeDeleteds = false)
    {
        if (id == null || !Guid.TryParse(id, out Guid guid))
            return new ActionResponse<Guid>
            {
                WasSuccessful = false,
                Message = "El identificador no es válido",
            };
        return await guid.IdValidator(repository, s => s.Id == serviceId && s.Supplier.Contacts.Any(c => c.PersonId.ToString() == id && c.Position == BusinessConstants.ContactPosition.Manager), includeDeleteds);
    }
}
