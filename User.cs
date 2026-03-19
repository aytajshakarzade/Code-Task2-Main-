using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Modeels
{
    public class User
    {
        private string _name;
        private string _email;

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }
        public string Email
        {
            get
            {
                return _email;
            }
            set
            {

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Email cannot be empty");
                }
                else
                {
                    _email = value;
                }

            }
        }
    }
}
