using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FluentStep.BLL.Validate
{
    public static class Validator
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Regex email cơ bản
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                return false;

            if (password.Length < 6 || password.Length > 32)
                return false;

            // Chỉ chứa chữ cái và số, không có ký tự đặc biệt
            return Regex.IsMatch(password, @"^[a-zA-Z0-9]+$");
        }




    }
}
