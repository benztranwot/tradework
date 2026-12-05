namespace TradeWork.Application.Common;

public enum ErrorType
{
    NotFound,
    Conflict,
}

public sealed record Error(ErrorType Type, string Code, string Message)
{
    public static Error NotFound(string code, string message) => new(ErrorType.NotFound, code, message);

    public static Error Conflict(string code, string message) => new(ErrorType.Conflict, code, message);
}