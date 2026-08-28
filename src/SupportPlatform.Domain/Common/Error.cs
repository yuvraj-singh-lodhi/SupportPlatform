namespace SupportPlatform.Domain.Common;

public record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("Error.NullValue", "Null value was provided");
    public static readonly Error NotFound = new("Error.NotFound", "Requested resource was not found");
    public static readonly Error InvalidOperation = new("Error.InvalidOperation", "Invalid operation requested");
    public static readonly Error Unauthorized = new("Error.Unauthorized", "Unauthorized action");
    public static readonly Error Validation = new("Error.Validation", "One or more validation failures occurred");
}
