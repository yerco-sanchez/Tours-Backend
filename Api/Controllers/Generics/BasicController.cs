using Domain.Interfaces.Entities;
using Domain.Interfaces.Repositories.Generics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Generics;


public class BasicController<T> : Controller where T : class, IBaseEntity
{
    private readonly IGenericRepository<T> _repository;

    public BasicController(IGenericRepository<T> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public virtual async Task<IActionResult> GetAsync()
    {
        var action = await _repository.GetAsync();

        if (action.WasSuccessful)
        {
            return Ok(action.Result);
        }
        return BadRequest();
    }

    [HttpGet("{id}")]
    public virtual async Task<IActionResult> GetAsync(Guid id)
    {
        var action = await _repository.GetAsync(id);
        if (action.WasSuccessful)
        {
            return Ok(action.Result);
        }
        return NotFound();
    }

    [HttpPost]
    public virtual async Task<IActionResult> PostAsync(T model)
    {
        var action = await _repository.AddAsync(model);
        if (action.WasSuccessful)
        {
            return Ok(action.Result);
        }
        return BadRequest(action.Message);
    }

    [HttpPut]
    public virtual async Task<IActionResult> PutAsync(T model)
    {
        var action = await _repository.UpdateAsync(model);
        if (action.WasSuccessful)
        {
            return Ok(action.Result);
        }
        return BadRequest(action.Message);
    }

    [HttpDelete("{id}")]
    public virtual async Task<IActionResult> DeleteAsync(Guid id)
    {
        var action = await _repository.DeleteAsync(id);
        if (action.WasSuccessful)
        {
            return Ok(action.Result);
        }
        return BadRequest(action.Message);
    }

}
