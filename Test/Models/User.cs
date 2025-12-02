using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Models
{
    public class User
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsFemale { get; set; }

        public User(string username, string email, string password, bool isFemale = false)
        {
            UserName = username;
            Email = email;
            Password = password;
            IsFemale = isFemale;
        }

    }
}
