using Lab1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Service
{
    internal class AuthSC
    {
        private readonly List<User> _users;
        public AuthSC()
        {
            _users = new List<User>
            {
                new Admin("1", "Admin", "Admin", "admin@gmail.com", "admin", "admin", "123456789"),
                new Doctor("2", "Doctor", "Doctor", "doctor@gmail.com", "doctor", "doctor", "123456789"),
                new Labour("3", "Labour", "Labour", "labour@gamil.com", "labour", "labour", "123456789"),
                new User("4", "User", "User", "user@gmail.com", "user", "user", "123456789")
            }; 

        }
        public User? Authenticate(string login, string password)
        {
            return _users.FirstOrDefault(u => u.UserLogin == login && u.UserPassword == password);
        }
    }
}