using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal static class Products
    {
        public static void PrintProducts(List<StoreItem> products)
        {
            foreach (StoreItem product in products)
            {
                product.PrintDetails();
            }
        }

        public static List<StoreItem> FilterExpiredProducts(List<StoreItem> items)
        {
            List<StoreItem> filtered = new List<StoreItem>();

            foreach (StoreItem item in items)
            {
                if (item is FoodItem food && food.IsExpired())
                {
                    filtered.Add(food);
                }
            }

            return filtered;
        }

        public static void CreateClothes()
        {
            Console.Clear();

            float price;
            string name, description, material, size, input = "";

            Console.WriteLine("Unesite ime proizvoda:");
            name = Console.ReadLine();

            while(!float.TryParse(input, out price))
            {
                Console.WriteLine("Unesi cijenu:");
                input = Console.ReadLine();
            }

            Console.WriteLine("Unesite opis:");
            description = Console.ReadLine();

            Console.WriteLine("Unesite materijal:");
            material = Console.ReadLine();

            Console.WriteLine("Unesite veličinu:");
            size = Console.ReadLine();

            ClothesItem item = new ClothesItem(name, price, description, size, material);
            Program.Products.Add(item);
            Console.Clear();
        }
        public static void CreateFood()
        {
            Console.Clear();

            float price;
            DateTime expirationDate = new DateTime();
            string name, description, input = "";

            Console.WriteLine("Unesite ime proizvoda:");
            name = Console.ReadLine();

            while (!float.TryParse(input, out price))
            {
                Console.WriteLine("Unesi cijenu:");
                input = Console.ReadLine();
            }

            while (!string.Equals(input, "0") && !DateTime.TryParse(input, out expirationDate))
            {
                Console.WriteLine("Unesi datum (DD/MM/YYYY) ili 0 za preskociti:");
                input = Console.ReadLine();
            }

            Console.WriteLine("Unesite opis:");
            description = Console.ReadLine();

            FoodItem item;

            if(expirationDate.CompareTo(new DateTime()) != 0)
            {
                item = new FoodItem(name, price, description, expirationDate);
            } else
            {
                item = new FoodItem(name, price, description);
            }

            Program.Products.Add(item);

            Console.Clear();
        }

        public static void DeleteProduct()
        {
            Console.Clear();

            Console.WriteLine("Unesite ime proizvoda koji želite obrisati:");
            string name = Console.ReadLine();
            string result;

            StoreItem product = Program.Products.Find(item => item.Name == name);

            Program.Products.Remove(product);

            result = product == null ? "Proizvod nije pronađen" : "Proizvod je obrisan";

            Console.WriteLine(result);
        }
    }
}
