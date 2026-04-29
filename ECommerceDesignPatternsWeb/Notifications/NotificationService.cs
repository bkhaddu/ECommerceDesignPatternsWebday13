namespace ECommerceDesignPatternsWeb.Notifications
{
    public interface IObserver
    {
        string Update(string message);
    }

    public class EmailNotification : IObserver
    {
        public string Update(string message)
        {
            return "Email Notification: " + message;
        }
    }

    public class SmsNotification : IObserver
    {
        public string Update(string message)
        {
            return "SMS Notification: " + message;
        }
    }

    public class NotificationService
    {
        private readonly List<IObserver> _observers = new List<IObserver>();

        public void Subscribe(IObserver observer)
        {
            _observers.Add(observer);
        }

        public List<string> Notify(string message)
        {
            List<string> notifications = new List<string>();

            foreach (var observer in _observers)
            {
                notifications.Add(observer.Update(message));
            }

            return notifications;
        }
    }
}