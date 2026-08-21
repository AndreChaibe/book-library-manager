namespace GerenciadorDeLivraria.Validators;

using GerenciadorDeLivraria.Communication;

public class ValidationResult
{
    public bool IsValid { get; private set; }
    public ResponseMessageJson? ErrorMessage { get; private set; }
    public int StatusCode { get; private set; } = 400;

    public static ValidationResult Success()=> new() { IsValid = true };

    public static ValidationResult Fail(ResponseMessageJson message, int statusCode = 400)
        => new() { IsValid = false, ErrorMessage = message, StatusCode = statusCode };
}