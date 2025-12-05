using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.DAL.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Full_Name { get; set; }
        public string Email { get; set; }
        public string Password_Hash { get; set; }
        public string Role { get; set; } = "student";
        public DateTime Created_At { get; set; } = DateTime.Now;

        // Navigation
        public ICollection<UserProgress> UserProgresses { get; set; }
        public ICollection<TestResult> TestResults { get; set; }
        public ICollection<UserLevel> UserLevels { get; set; } = new List<UserLevel>();

     
    }

}
