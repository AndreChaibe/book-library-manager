namespace GerenciadorDeLivraria.Communication;

public class ResponseMessageJson(string message)
{
   public string Message { get; private set; } = message;
}