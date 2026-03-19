using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Modeels
{
    public class Product
    {
        private string _name;
        private int _price;
        private int _stock;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public int Price
        {
            get { return _price; }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Price must be greater than 0");
                }
                else
                {
                    _price = value;
                }
            }
        }
        public int Stock
        {
            get { return _stock; }
            set
            {
                if (value<0)
                {
                    Console.WriteLine("Stock cannot be negative");
                }
                else
                {
                    _stock = value;
                }
            }
        }
        public Product(string name, int price, int stock)
        {
            Name = name;
            Price = price;
            Stock = stock;
            Console.WriteLine("Product worked");
        }
    }
}
