namespace BarberBoss.Exception.ExceptionsBase;

/// <summary>
/// Base de todas as exceções de negócio da aplicação.
/// Cada exceção filha informa o status HTTP e as mensagens que o
/// ExceptionFilter da API devolve ao cliente.
/// </summary>
public abstract class BarberBossException : System.Exception
{
    protected BarberBossException(string message) : base(message)
    {
    }

    // Status HTTP da resposta (400, 404, ...)
    public abstract int StatusCode { get; }

    // Mensagens que vão no corpo { "errorMessages": [...] }
    public abstract List<string> GetErrors();
}
