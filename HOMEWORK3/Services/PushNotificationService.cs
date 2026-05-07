using HOMEWORK3.Interfaces;

namespace HOMEWORK3.Services
{
    public class PushNotificationService : INotificationService
    {
        public string Name => "Push";
        public void SendMessage(string message)
        {
            Console.WriteLine(message);

            if (new Random().Next(0, 10) < 5)
                throw new Exception("Случайная ошибка");
        }
    }
}