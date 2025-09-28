using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Model
{
    internal class Doctor: User
    {
        public Doctor(string userId, string userName, string userSurname, string userEmail, string userPassword, string userLogin, string userPhone)
            : base(userId, userName, userSurname, userEmail, userPassword, userLogin, userPhone)
        {
            Role = UserRole.Doctor;
        }
    }
}
