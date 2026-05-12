namespace ConsoleApp1;

public interface IEmailSender
{
    Task Send(string to, string subject, string body);
}