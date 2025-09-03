using Domain.Entities.ActionResponse;
using System.ComponentModel.DataAnnotations;

namespace Aplication.Validators;

public static class ModelValidator
{
    public static ActionResponse<T> TryValidateModel<T>(this T model) where T : class
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);

        bool isValid = Validator.TryValidateObject(model, context, results, true);

        if (isValid)
            return new ActionResponse<T>
            {
                Result = model,
            };

        var errors = string.Join(" | ", results.Select(r => r.ErrorMessage));

        return new ActionResponse<T>
        {
            WasSuccessful = false,
            Message = errors,
            ResultCode = ResultCode.InputError,
        };
    }
}
