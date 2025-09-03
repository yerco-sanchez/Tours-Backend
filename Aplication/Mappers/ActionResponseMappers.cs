using Domain.Entities.ActionResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Mappers;

public static class ActionResponseMappers
{
    public static ActionResponse<Tout> ChangeNullActionResponseType<Tin, Tout>(this ActionResponse<Tin> actionResponse, string? message = null)
    {
        return new ActionResponse<Tout>
        {
            Message = message ?? actionResponse.Message,
            ResultCode = actionResponse.ResultCode,
            WasSuccessful = actionResponse.WasSuccessful
        };
    }
}
