namespace Desafio.SharedKernel.Result;

public enum ErrorType
{
    NotFound,
    Validation,
    Conflict,
    Unauthorized,
    Unexpected
}

public record Error(string Code, ErrorType Type, string Description)
{
    public static readonly Error None = new(string.Empty, ErrorType.Unexpected, string.Empty);
}
