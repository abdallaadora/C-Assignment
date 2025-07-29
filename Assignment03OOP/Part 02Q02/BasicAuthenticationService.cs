using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment03OOP.Part_02Q02
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        string[] Usernames = { "admin", "user" , "abdalla" };
        string[] Passwords = { "1234", "123pass" , "pass123" };

        string[] Roles = ["Admin" ,"Administrator" ,"user"]; 



      
        public bool AuthenticateUser(string username, string password)
        {
            for (int i = 0; i < Usernames.Length; i++) {
                if (username == Usernames[i] && password == Passwords[i]) return true;
            }
            return false;
        }

        public bool AuthorizeUser(string username, string role)
        {
            for (int i = 0; i < Usernames.Length; i++)
            {
                if (username == Usernames[i] && role == Roles[i]) return true;
            }
            return false;
        }
    }
}
