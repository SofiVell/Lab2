using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Model
{
    internal class User
    {
        public string UserId;
        public string UserName;
        public string UserSurname;
        public string UserEmail;
        public string UserPassword;
        public string UserLogin;
        public string UserPhone;
        public UserRole Role;
        private readonly DateTime dateofbirth;

        public User(string userId, string userName, string userSurname, string userEmail, string userPassword, string userLogin, string userPhone)
        {
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            UserName = userName ?? throw new ArgumentNullException(nameof(userName));
            UserSurname = userSurname ?? throw new ArgumentNullException(nameof(userSurname));
            UserEmail = userEmail ?? throw new ArgumentNullException(nameof(userEmail));
            UserPassword = userPassword ?? throw new ArgumentNullException(nameof(userPassword));
            UserLogin = userLogin ?? throw new ArgumentNullException(nameof(userLogin));
            UserPhone = userPhone ?? throw new ArgumentNullException(nameof(userPhone));
        }
        private int Age()
        {
            int age = DateTime.Now.Year - dateofbirth.Year;
            if (DateTime.Now.DayOfYear < dateofbirth.DayOfYear)
                age--;
            return age;
        }
    }
    public enum UserRole
    {
        Admin,
        Labour, 
        Doctor,
        User
    }
}
