using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_System.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public required string PasswordHash { get; set; }
        public string Role { get; set; } = "";
    }
}
