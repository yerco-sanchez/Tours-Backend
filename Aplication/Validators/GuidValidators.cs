using Aplication.Mappers;
using Domain.Entities.ActionResponse;
using Domain.Interfaces.Entities;
using Domain.Interfaces.Repositories.Generics;
using System.Linq.Expressions;

namespace Aplication.Validators;

public static class GuidValidators
{
    public static async Task<ActionResponse<Guid>> IdValidator<T>(
        this string? id, 
        IGenericRepository<T> repository, 
        bool includeDeleteds = false) where T : IBaseEntity
    {
        if (id == null || !Guid.TryParse(id, out Guid guid))
            return new ActionResponse<Guid>
            {
                WasSuccessful = false,
                Message = "El identificador no es válido",
            };
        return await guid.IdValidator(repository, includeDeleteds);
    }

    public static async Task<ActionResponse<Guid>> IdValidator<T>(
        this Guid id, 
        IGenericRepository<T> repository,
        bool includeDeleteds = false) where T : IBaseEntity
    {
        var existingEntity = await id.GetIdValidatedEntity(repository, includeDeleteds);

        if (!existingEntity.WasSuccessful)
            return existingEntity.ChangeNullActionResponseType<T, Guid>();

        return new ActionResponse<Guid>
        {
            Result = id
        };
    }

    public static async Task<ActionResponse<T>> GetIdValidatedEntity<T>(
        this Guid id, 
        IGenericRepository<T> repository,
        bool includeDeleteds = false) where T : IBaseEntity
    {
        var existingEntity = await repository.GetAsync(id, includeDeleteds);

        if (!existingEntity.WasSuccessful)
            return new ActionResponse<T>
            {
                WasSuccessful = false,
                Message = "El identificador no corresponde con una entidad válida",
            };

        return new ActionResponse<T>
        {
            Result = existingEntity.Result
        };
    }

    public static async Task<ActionResponse<T>> GetIdValidatedEntity<T>(
        this string id, 
        IGenericRepository<T> repository,
        bool includeDeleteds) where T : IBaseEntity
    {
        if (!Guid.TryParse(id, out Guid guid))
            return new ActionResponse<T>
            {
                WasSuccessful = false,
                Message = "El identificador no es válido",
            };

        return await guid.GetIdValidatedEntity(repository, includeDeleteds);
    }


    public static async Task<ActionResponse<Guid>> IdValidator<T>(
        this string? id,
        IGenericRepository<T> repository,
        Expression<Func<T, bool>> predicate,
        bool includeDeleteds = false) where T : IBaseEntity
    {
        if (id == null || !Guid.TryParse(id, out Guid guid))
            return new ActionResponse<Guid>
            {
                WasSuccessful = false,
                Message = "El identificador no es válido",
            };
        return await guid.IdValidator(repository, predicate, includeDeleteds);
    }


    public static async Task<ActionResponse<Guid>> IdValidator<T>(
        this Guid id,
        IGenericRepository<T> repository,
        Expression<Func<T, bool>> predicate,
        bool includeDeleteds = false) where T : IBaseEntity
    {
        var existingEntity = await id.GetIdValidatedEntity(repository, predicate, includeDeleteds);

        if (!existingEntity.WasSuccessful)
            return existingEntity.ChangeNullActionResponseType<T, Guid>();

        return new ActionResponse<Guid>
        {
            Result = id
        };
    }

    public static async Task<ActionResponse<T>> GetIdValidatedEntity<T>(
        this Guid id,
        IGenericRepository<T> repository,
        Expression<Func<T, bool>> predicate,
        bool includeDeleteds = false) where T : IBaseEntity
    {
        var existingEntity = await repository.GetAsync(predicate);

        if (!existingEntity.WasSuccessful || (existingEntity.Result!.IsActive == false && includeDeleteds))
            return new ActionResponse<T>
            {
                WasSuccessful = false,
                Message = "El identificador no corresponde con una entidad válida",
            };

        return new ActionResponse<T>
        {
            Result = existingEntity.Result
        };
    }

    public static async Task<ActionResponse<T>> GetIdValidatedEntity<T>(
        this string id,
        IGenericRepository<T> repository,
        Expression<Func<T, bool>> predicate,
        bool includeDeleteds) where T : IBaseEntity
    {
        if (!Guid.TryParse(id, out Guid guid))
            return new ActionResponse<T>
            {
                WasSuccessful = false,
                Message = "El identificador no es válido",
            };

        return await guid.GetIdValidatedEntity(repository, predicate, includeDeleteds);
    }
}
