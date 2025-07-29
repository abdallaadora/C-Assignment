namespace Assignment03OOP.Part_02Q02
{
    internal interface IAuthenticationService
    {
        bool AuthenticateUser(string username , string password);

        bool AuthorizeUser(string username, string role); 
    }
}
