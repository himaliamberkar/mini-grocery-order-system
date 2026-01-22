namespace GroceryApi.Services;

public class OrderServiceResult<T>
{
    public bool Success { get; private set; }
    public string? Error { get; private set; }
    public T? Data { get; private set; }

    public static OrderServiceResult<T> Ok(T data)
    {
        return new OrderServiceResult<T> { Success = true, Data = data };
    }

    public static OrderServiceResult<T> Fail(string error)
    {
        return new OrderServiceResult<T> { Success = false, Error = error };
    }
}
