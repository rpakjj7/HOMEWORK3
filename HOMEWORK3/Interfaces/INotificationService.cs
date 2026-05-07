namespace HOMEWORK3.Interfaces
{
    public interface INotificationService
    {
        string Name { get; }
        void SendMessage(string message);
    }
}
