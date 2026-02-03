using System;
using System.Collections.Generic;
using System.Text;

namespace IrsadTelecom
{
    public class Product(string brand, string model, decimal price)
    {
        public string Brand { get; set; } = brand;
        public string Model { get; set; } = model;
        public decimal Price { get; set; } = price;
     
    }
}
