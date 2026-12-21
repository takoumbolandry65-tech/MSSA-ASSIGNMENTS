using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeeManagementApp
{
    public class Coffee : Beverage
    {
        public string RoastType { get; set; } = string.Empty;

        public string Caffeine { get; set; } = string.Empty;
    }
}