using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolarSystemInstallation.Domain.Models
{
    public class MenuModel
    {
        public int MenuId { get; set; }
        public string MenuName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? Url { get; set; }
        public string? CreatedBy { get; set; }
    }
}
