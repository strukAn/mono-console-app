using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Program
    {
        public static bool IsRunning = true; 

        public static List<StoreItem> Products = new List<StoreItem>();
        static void Main(string[] args)
        {
            while (IsRunning)
            {
                Menu.MainMenu();
            }
        }
    }
}
