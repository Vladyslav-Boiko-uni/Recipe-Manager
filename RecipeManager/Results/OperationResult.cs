namespace RecipeManager.Results;

public class OperationResult<TStatus, TData>
    where TStatus : struct, Enum
    where TData : class
{
    public TStatus Status { get; set; }

    public TData? Data { get; set; }

    public string Message { get; set; } = string.Empty;
}