namespace BarberBoss.Communication.Responses;

public class ResponseErrorJson
{

  public List<string> ErrorMessages { get; set; } = new List<string>();
  
    // retorna uma mensagem de erro
    public ResponseErrorJson(string errorMessage)
    {
        ErrorMessages = [errorMessage];
    }

    // retorna uma lista de mensagens de erro
    public ResponseErrorJson(List<string> errorMessages)
    {
        ErrorMessages = errorMessages;
    }
}