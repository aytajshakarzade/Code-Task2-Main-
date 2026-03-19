using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Modeels
{
    public class Admin : User
    {
        private string _role;
        public string Role
        {
            get
            {
                return _role;
            }
                set
            {
                _role = value;
            }
        }

    }
}
