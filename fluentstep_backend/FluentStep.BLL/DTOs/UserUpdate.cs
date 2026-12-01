using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.DTOs
{
    public class UserUpdate
    {
        public string Full_Name { get; set; }
        public string Email { get; set; }
        public string Password_Hash { get; set; }
    }
}
