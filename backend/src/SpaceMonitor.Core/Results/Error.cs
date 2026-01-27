namespace SpaceMonitor.Core.Results;

public record Error(string Code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("Error.NullValue", "Null value was provided");

    public static Error NotFound(string entityName, object id) =>
        new($"{entityName}.NotFound", $"{entityName} with identifier '{id}' was not found.");

    public static Error Validation(string message) =>
        new("Validation.Error", message);

    public static Error Conflict(string message) =>
        new("Conflict.Error", message);

    public static Error Unauthorized(string message = "Unauthorized access") =>
        new("Unauthorized.Error", message);

    public static Error ExternalService(string serviceName, string message) =>
        new($"{serviceName}.Error", message);
}