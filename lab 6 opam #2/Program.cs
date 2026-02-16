using System;
using System.Collections.Generic;

namespace Task2_Clients
{
    public abstract class Client
    {
        public string Name { get; set; }

        public Client(string name)
        {
            Name = name;
        }

        public abstract double CalculateDiscount(double price);
    }

    public class VIP : Client
    {
        public VIP(string name) : base(name) { }

        public override double CalculateDiscount(double price)
        {
            double discount = price * 0.20;
            Console.WriteLine($"[VIP] {Name}: Знижка 20% (-{discount} грн).");
            return price - discount;
        }
    }

    public class Regular : Client
    {
        public Regular(string name) : base(name) { }

        public override double CalculateDiscount(double price)
        {
            double discount = price * 0.10;
            Console.WriteLine($"[Regular] {Name}: Знижка 10% (-{discount} грн).");
            return price - discount;
        }
    }

    public class NewGuest : Client
    {
        public NewGuest(string name) : base(name) { }

        public override double CalculateDiscount(double price)
        {
            Console.WriteLine($"[NewGuest] {Name}: Знижка відсутня.");
            return price;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== ЗАВДАННЯ 2: Система знижок (Варіант 29) ===\n");

            List<Client> clients = new List<Client>
            {
                new VIP("Кирило Фурик"),
                new Regular("Марія Іваненко"),
                new NewGuest("Петро Петренко")
            };

            double basePrice = 2000.0; 
            Console.WriteLine($"Базова ціна послуги: {basePrice} грн\n");

            foreach (var client in clients)
            {
                double finalPrice = client.CalculateDiscount(basePrice);
                Console.WriteLine($" -> До сплати: {finalPrice} грн\n");
            }

            Console.ReadKey();
        }
    }
}