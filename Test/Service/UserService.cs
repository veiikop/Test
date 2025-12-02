using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Models;

namespace Test.Service
{
    public class UserService : IUserService
    {

        private List<User> users = new List<User>
        {
            new User("Ivanov", "ivanov123", "ivanov@mail.ru")
        };
        public void RegisterAsync(User user)
        {
            if (!UserExist(user.Email))
            {
                users.Add(user);
            }
        }

        public bool UserExist(string email)
        {
            return users.Any(users =>  users.Email == email);
        }
    }
}
