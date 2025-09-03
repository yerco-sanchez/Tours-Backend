namespace Domain.Entities.ActionResponse;

public enum ResultCode
{
    Ok = 0,
    NotFound = 1,
    DatabaseError = 2,
    InputError = 3,
}

public class ActionResponse<T>
{
    public bool WasSuccessful { get; set; } = true;
    public string? Message { get; set; }
    public ResultCode ResultCode { get; set; } = ResultCode.Ok;
    public T? Result { get; set; }
}
