using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    enum MainMenuChoices
    {
        Exit,
        DisplayProducts,
        AddProduct,
        DeleteProduct
    }

    enum DisplayProductsChoices
    {
        Exit,
        ShowAll,
        ShowExpired,
        Back
    }
    enum PickProductTypeChoices
    {
        Exit,
        Clothes,
        Food,
        Back
    }
    internal class Menu
    {
        private static void PrintMenu(List<string> choices)
        {
            Console.Clear();

            string menu = "";

            foreach (string choice in choices)
            {
                menu += choice + "\n";
            }

            Console.WriteLine(menu);
        }

        private static int SelectChoice(int numOfChoices)
        {
            Console.WriteLine($"\nOdaberi iz izbornika:");

            ConsoleKeyInfo keyInfo = Console.ReadKey();

            int selection = (int)Char.GetNumericValue(keyInfo.KeyChar);

            while (!Char.IsDigit(keyInfo.KeyChar) || selection < 0 || selection > numOfChoices - 1)
            {
                Console.WriteLine($"\nUnos mora biti jedan od ponuđenih brojeva!");
                Console.WriteLine($"Ponovi odabir: ");
                keyInfo = Console.ReadKey();
                selection = (int)Char.GetNumericValue(keyInfo.KeyChar);
            }

            return selection;
        }

        public static void MainMenu()
        {
            if (!Program.IsRunning)
            {
                return;
            }

            List<string> choices = new List<string>();

            choices.Add("1. Prikaži proizvode");
            choices.Add("2. Dodaj proizvod");
            choices.Add("3. Obriši proizvod");
            choices.Add("0. Prekini program");

            PrintMenu(choices);
            int choice = SelectChoice(choices.Count);

            switch ((MainMenuChoices)choice)
            {
                case MainMenuChoices.DisplayProducts:
                    DisplayProducts(Program.Products);
                    return;
                case MainMenuChoices.AddProduct:
                    PickProductType();
                    return;
                case MainMenuChoices.DeleteProduct:
                    Products.DeleteProduct();
                    return;
                case MainMenuChoices.Exit:
                    Program.IsRunning = false;
                    return;
            }
        }

        public static void DisplayProducts(List<StoreItem> products)
        {
            

            List<string> choices = new List<string>();

            choices.Add("1. Prikaži sve proizvode");
            choices.Add("2. Prikaži istekle proizvode");
            choices.Add("3. Vrati se na main menu");
            choices.Add("0. Prekini program");

            PrintMenu(choices);
            int choice = -1;
            
            while((DisplayProductsChoices)choice != DisplayProductsChoices.Back)
            {
                choice = SelectChoice(choices.Count);

                switch ((DisplayProductsChoices)choice)
                {
                    case DisplayProductsChoices.ShowAll:
                        PrintMenu(choices);

                        Products.PrintProducts(products);
                        break;
                    case DisplayProductsChoices.ShowExpired:
                        PrintMenu(choices);
                        List<StoreItem> filtered = Products.FilterExpiredProducts(products);

                        Products.PrintProducts(filtered);
                        break;
                    case DisplayProductsChoices.Exit:
                        Program.IsRunning = false;
                        return;
                }
            }

        }

        public static void PickProductType()
        {
            List<string> choices = new List<string>();

            choices.Add("1. Odjeća");
            choices.Add("2. Hrana i piće");
            choices.Add("3. Vrati se na main menu");
            choices.Add("0. Prekini program");

            PrintMenu(choices);
            int choice = -1;

            while ((PickProductTypeChoices)choice != PickProductTypeChoices.Back)
            {
                choice = SelectChoice(choices.Count);

                switch ((PickProductTypeChoices)choice)
                {
                    case PickProductTypeChoices.Clothes:
                        Products.CreateClothes();
                        return;
                    case PickProductTypeChoices.Food:
                        Products.CreateFood();
                        return;
                    case PickProductTypeChoices.Exit:
                        Program.IsRunning = false;
                        return;
                }
            }
        }
    }
}
