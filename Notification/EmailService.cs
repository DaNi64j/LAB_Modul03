// Email.
public class EmailService : IMessageService
{
    public void Send(string message)
    {
        Console.WriteLine($"Отправка Email: {message}");
    }
}