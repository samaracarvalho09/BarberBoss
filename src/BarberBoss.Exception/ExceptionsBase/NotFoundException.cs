using System.Net;

namespace BarberBoss.Exception.ExceptionsBase;

/// <summary>
/// Registro não encontrado (404 Not Found), por exemplo um faturamento
/// com id inexistente no GET, PUT ou DELETE.
/// </summary>
public class NotFoundException : BarberBossException
{
    public NotFoundException(string message) : base(message)
    {
    }

    public override int StatusCode => (int)HttpStatusCode.NotFound;

    public override List<string> GetErrors()
    {
        return [Message];
    }
}
