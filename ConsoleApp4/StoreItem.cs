using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal abstract class StoreItem
    {
        public string Name { get; set; }

        public float Price { get; set; }

        protected string Description { get; set; }

        public abstract void PrintDetails();
    }
}
