using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Modeels
{
    public class Phone : Product
    {
        public string Brand { get; set; }
        public int Storage { get; set; }
        public Phone(string name, int price, int stock, string brand, int storage) : base(name, price, stock)
        {
            Brand = brand;
            Storage = storage;
            Console.WriteLine("Phone worked");
        }
    }

}
