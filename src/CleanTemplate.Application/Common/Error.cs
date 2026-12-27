namespace CleanTemplate.Application.Common;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
}

/// <summary>An expected failure. The API turns it into a problem details response.</summary>
/// <param name="Code">Stable identifier that clients can rely on, such as "Order.NotFound".</param>
/// <param name="Description">Explanation for people.</param>
/// <param name="Type">Decides the HTTP status code.</param>
public sealed record Error(string Code, string Description, ErrorType Type)
{
    public static Error Validation(string code, string description) => new(code, description, ErrorType.Validation);

    public static Error NotFound(string code, string description) => new(code, description, ErrorType.NotFound);

    public static Error Conflict(string code, string description) => new(code, description, ErrorType.Conflict);
}
