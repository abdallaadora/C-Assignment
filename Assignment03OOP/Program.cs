using Assignment03OOP.Part_02Q01;
using Assignment03OOP.Part_02Q02;
using Assignment03OOP.Part_02Q03;

namespace Assignment03OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            //Question 1: ==> B
            //Question 2: ==> A
            //Question 3: ==> B
            //Question 4: ==> B
            //Question 5: ==> D
            //Question 6: ==> A
            //Question 7: ==> B
            //Question 8: ==> A
            //Question 9: ==> B
            //Question 10: ==> C
            #endregion

            #region Part 02 Q01
            //Circle circle = new Circle(3);
            //circle.DisplayShapeInfo();


            //Rectangle rectangle = new Rectangle(10,20);
            //rectangle.DisplayShapeInfo(); 
            #endregion

            #region Part 02 Q02

            // BasicAuthenticationService basicAuthenticationService = new BasicAuthenticationService();

            // Console.Write("Please Enter The User Name :");
            // string? userName = Console.ReadLine();
            // Console.Write("Please Enter The User Password :");
            // string? userPassword =  Console.ReadLine();


            //if(basicAuthenticationService.AuthenticateUser(userName , userPassword))
            // {
            //     Console.WriteLine("Authentication successful!");
            //     Console.Write("Please Enter The Role :");
            //     string? role = Console.ReadLine();
            //     if (basicAuthenticationService.AuthorizeUser(userName, role)) 
            //          Console.WriteLine($"{userName} is authorized for this role");
            //     else Console.WriteLine($"{userName} is NOT authorized for this role");

            // }
            //else Console.WriteLine("Authentication failed");
            #endregion

            #region Part 02 Q03
            EmailNotificationService emailNotificationService = new EmailNotificationService();
            emailNotificationService.SendNotification("radwaa.route@gmail.com", "Well Done , Keep Going");
            Console.WriteLine();
            SmsNotificationService smsNotificationService = new SmsNotificationService();
            smsNotificationService.SendNotification("+201093749909", "Code Is : C44-G03-OOP3");
            Console.WriteLine();
            PushNotificationService pushNotificationService = new PushNotificationService();
            pushNotificationService.SendNotification("ay haga", "ay haga");
            #endregion
        }
    }

}
