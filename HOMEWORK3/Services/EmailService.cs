using HOMEWORK3.Interfaces;

namespace HOMEWORK3.Services
{
    public class EmailService : INotificationService
    {
        public string Name => "Email";
        public void SendMessage(string message)
        {
            Console.WriteLine("Email - " + message);

            if (new Random().Next(0, 10) < 5)
                throw new Exception("Случайная ошибка");
        }
    }
}