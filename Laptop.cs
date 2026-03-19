using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Modeels
{
    public class Laptop : Product
    {
        public int RAM { get; set; }
        public string Processor { get; set; }
        public Laptop(string name, int price, int stock, int ram, string processor) : base(name, price, stock)
        {
            RAM = ram;
            Processor = processor;
            Console.WriteLine("Laptop worked");
        }
    }
}
