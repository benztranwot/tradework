namespace TradeWork.Application.Common;

public enum ErrorType
{
    Unauthorized,
    Conflict,
}

public sealed record Error(ErrorType Type, string Code, string Message)
{
    public static Error Unauthorized(string code, string message) => new(ErrorType.Unauthorized, code, message);

    public static Error Conflict(string code, string message) => new(ErrorType.Conflict, code, message);
}