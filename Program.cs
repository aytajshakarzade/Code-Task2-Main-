using System;
using ConsoleApp1.Modeels;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer c1 = new Customer();
            c1.Name = "Aytaj";
            c1.Email = "aytaj@mail.com";
            c1.Balance = 500;

            Admin a1 = new Admin();
            a1.Name = "Admin";
            a1.Email = "admin@mail.com";
            a1.Role = "SuperAdmin";

            Phone p1 = new Phone("iPhone", 3800, 17, "Apple", 256);
            Laptop l1 = new Laptop("Dell", 3000, 5, 16, "i7");

            Order o1 = new Order(c1, p1, 2);

            Console.WriteLine(c1.Name);
            Console.WriteLine(a1.Role);
            Console.WriteLine(p1.Brand);
            Console.WriteLine(l1.Processor);
            Console.WriteLine(o1.TotalPrice);

            Console.ReadLine();
        }
    }
}