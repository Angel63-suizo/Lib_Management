using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.model
{
    public class Users
    {
        public int UserId { get; set; }
        public string IdNumber { get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }

        public string FullName(string FirstName, string Lastname)
        {
            return FirstName + " " + LastName;
        }

        public bool Login(string username, string password)
        {
            return PasswordHash == UserRepository.HashPassword(password);
        }
    }
}
