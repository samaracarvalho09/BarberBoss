namespace BarberBoss.Communication.Responses;

/// <summary>
/// Formato único de todas as respostas de erro da API:
/// { "errorMessages": ["mensagem 1", "mensagem 2"] }
/// </summary>
public class ResponseErrorJson
{
    public List<string> ErrorMessages { get; set; } = new List<string>();

    // Erro com uma única mensagem (ex.: 404, 500)
    public ResponseErrorJson(string errorMessage)
    {
        ErrorMessages = [errorMessage];
    }

    // Erro com várias mensagens (ex.: 400 com todas as validações que falharam)
    public ResponseErrorJson(List<string> errorMessages)
    {
        ErrorMessages = errorMessages;
    }
}
