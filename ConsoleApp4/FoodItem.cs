using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class FoodItem : StoreItem, IExpireable
    {
        public FoodItem(string name, float price, string description, DateTime expirationDate)
        {
            this.Name = name;
            this.Price = price;
            this.Description = description;
            this.ExpieryDate = expirationDate;
        }

        public FoodItem(string name, float price, string description)
        {
            this.Name = name;
            this.Price = price;
            this.Description = description;

            Random rand = new Random();
            int daysUntilExpiery = rand.Next(-15, 240);

            ExpieryDate = DateTime.Now.AddDays(daysUntilExpiery);
        }

        private DateTime ExpieryDate;

        public override void PrintDetails()
        {
            string expieryText = IsExpired() ? "Istekao je rok trajanja proizvoda" : $"Rok trajanja do: ${this.ExpieryDate}";

            Console.WriteLine($"\nIme proizvoda: {this.Name}\n" +
                $"Cijena: {this.Price}\n" +
                $"Opis: {this.Description}\n" +
                expieryText);
        }

        public bool IsExpired()
        {
            return this.ExpieryDate.CompareTo(DateTime.Now) > 0;
        }
    }
}
