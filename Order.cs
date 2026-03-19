using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Modeels
{
    public class Order
    {
        private int _quantity;
        public Customer Customer { get; set; }
        public Product Product { get; set; }
        public int Quantity
        {
            get
            {
                return _quantity;
            }
            set
            {
                if (value <= 0)
                {
                    Console.WriteLine("Quantity must be greater than 0");
                }
                else
                {
                    _quantity = value;
                }
            }
        }
        public double TotalPrice
        {
            get
            {
                return Product.Price * Quantity;
            }
        }
        public Order(Customer customer, Product product, int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine("Quantity must be greater than 0");
                return;
            }

            if (product.Stock < quantity)
            {
                Console.WriteLine("Not enough stock");
                return;
            }

            Customer = customer;
            Product = product;
            Quantity = quantity;

            product.Stock -= quantity;

        }
    }
}
