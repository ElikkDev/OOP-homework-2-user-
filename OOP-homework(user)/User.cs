using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class User
    {
        private static int _idCounter = 0;
        public int Id { get; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        private string _password;
        public int Age { get; set; }


        public User(string fullname , string email, string password, int age)
        {
            _idCounter++;
            Id = _idCounter;
            Fullname = fullname;
            Email = email;
            _password = password;
            Age = age;
        }

        public bool PasswordChecker(string password)
        {
            bool isUpper = false;
            bool isLower = false;
            bool isDigit = false;


            if (password.Length < 8)
            {
                return false;
            }

            foreach (char c in password)
            {
                if (char.IsUpper(c)) isUpper = true;
                else if (char.IsLower(c)) isLower = true;
                else if (char.IsDigit(c)) isDigit = true;
            }

            return isUpper && isLower && isDigit;
        }

        public string GetInfo()
        {
            return $"{Id}) Name:{Fullname}, Email:{Email} ";

        }







    }

    
}
