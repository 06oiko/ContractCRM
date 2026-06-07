namespace ContractCRM.Infrastructure.Identity;

public sealed class LoginResult
{
    private LoginResult(bool succeeded, string? errorMessage)
    {
        Succeeded = succeeded;
        ErrorMessage = errorMessage;
    }

    public bool Succeeded { get; }
    public string? ErrorMessage { get; }

    public static LoginResult Success() => new(true, null);

    public static LoginResult Failure(string errorMessage) =>
        new(false, errorMessage);
}
