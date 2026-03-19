using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Modeels
{
    public class Customer : User
    {
        private double _balance;
        public double Balance
        {
            get
            {
                return _balance;
            }
            set
            {
                if (value<0)
                {
                    Console.WriteLine("Balance cannot be negative");
                }
                else
                {
                    _balance = value;
                }
            }
        }
    }
}
