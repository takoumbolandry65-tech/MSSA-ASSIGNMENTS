using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeeManagementApp
{
    public abstract class Beverage
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Size { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }
}
