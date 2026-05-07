
using HOMEWORK3.Interfaces;

namespace HOMEWORK3.Services
{
    public class SmsService : INotificationService
    {
        public string Name => "Sms";
        public void SendMessage(string message)
        {
            Console.WriteLine("Sms - " + message);

            if (new Random().Next(0, 10) < 5)
                throw new Exception("Случайная ошибка");
        }
    }
}
