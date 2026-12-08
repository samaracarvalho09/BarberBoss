using System.Net;

namespace BarberBoss.Exception.ExceptionsBase;

/// <summary>
/// Dados inválidos (400 Bad Request). Lançada pelos use cases quando o
/// validador encontra erros; carrega todas as mensagens de uma vez.
/// </summary>
public class ErrorOnValidationException : BarberBossException
{
    private readonly List<string> _errors;

    public ErrorOnValidationException(List<string> errors) : base(string.Empty)
    {
        _errors = errors;
    }

    public override int StatusCode => (int)HttpStatusCode.BadRequest;

    public override List<string> GetErrors()
    {
        return _errors;
    }
}
