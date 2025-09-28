using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Model
{
    internal class Labour: User
    {
        public Labour(string userId, string userName, string userSurname, string userEmail, string userPassword, string userLogin, string userPhone)
            : base(userId, userName, userSurname, userEmail, userPassword, userLogin, userPhone)
        {
            Role = UserRole.Labour;
        }
    }
}
