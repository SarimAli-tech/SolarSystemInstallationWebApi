using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarSystemInstallation.Domain.Models
{
    public class RegisterUser
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "Customer";
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "Admin";
    }
}
