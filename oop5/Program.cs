using System;

namespace oop5
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            var circle = new Circle(5);
            circle.DisplayShapeInfo();

            var rect = new Rectangle(4, 6);
            rect.DisplayShapeInfo();
            #endregion

            #region Question 2 
            IAuthenticationService authService = new BasicAuthenticationService();

            bool isAuthenticated = authService.AuthenticateUser("admin", "1234");
            Console.WriteLine("Authenticated: " + isAuthenticated);

            bool isAuthorized = authService.AuthorizeUser("admin", "AdminRole");
            Console.WriteLine("Authorized: " + isAuthorized);
            #endregion

            #region Question 3
            INotificationService emailService = new EmailNotificationService();
            INotificationService smsService = new SmsNotificationService();
            INotificationService pushService = new PushNotificationService();

            emailService.SendNotification("user@example.com", "Hello from Email!");
            smsService.SendNotification("+1234567890", "Hello from SMS!");
            pushService.SendNotification("Device123", "Hello from Push Notification!");
            #endregion
        }
    }
}