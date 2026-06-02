using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class ClothesItem : StoreItem
    {
        public ClothesItem(string name, float price, string description, string size, string material) {
            this.Name = name;
            this.Price = price;
            this.Description = description;
            this.size = size;
            this.material = material;
        }

        public ClothesItem(string name, float price, string description, string size)
        {
            this.Name = name;
            this.Price = price;
            this.Description = description;
            this.size = size;
        }
        public ClothesItem(string name, float price, string size)
        {
            this.Name = name;
            this.Price = price;
            this.size = size;
        }


        public string material;
        public string size;

        public override void PrintDetails()
        {
            Console.WriteLine($"\nIme proizvoda: {this.Name}\n" +
                $"Cijena: {this.Price}\n" +
                $"Opis: {this.Description}\n" +
                $"Veličina: {this.size}\n" +
                $"Materijal: {this.material}");
        }
    }
}
