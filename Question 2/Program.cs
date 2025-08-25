namespace Question_2
{
    public interface IAuthenticationService
    {
        bool AuthenticateUser(string username, string password);
        bool AuthorizeUser(string username, string role);
    }

    public class BasicAuthenticationService : IAuthenticationService
    {
        public bool AuthenticateUser(string username, string password)
        {
            return false;
        }

        public bool AuthorizeUser(string username, string role)
        {
            return false;
        }
    }
    #region Question 3

    
    public interface INotificationService
    {
        void SendNotification(string recipient, string message);
    }

    public class EmailNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Email To: {recipient} Message: {message}");
        }
    }

    public class SmsNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"SMS To: {recipient} Message: {message}");
        }
    }

    public class PushNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Push To: {recipient} Message: {message}");
        }
    }
    #endregion

    class Program
    {
        static void Main(string[] args)
        {
            INotificationService email = new EmailNotificationService();
            INotificationService sms = new SmsNotificationService();
            INotificationService push = new PushNotificationService();

            email.SendNotification("asd.com", "Welcome, Alice!");
            sms.SendNotification("23123", "Your code is 123456");
            push.SendNotification("31232131", "You have a new message");

            
        }
    }
}
