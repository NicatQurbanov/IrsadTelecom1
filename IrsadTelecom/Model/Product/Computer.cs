using System;
using System.Collections.Generic;
using System.Text;

namespace IrsadTelecom
{
    public class Computer(string brand, string model, decimal price, string MACAddress) : Product(brand, model, price)  
    {
        public string MACAddress { get; set; } = MACAddress;
    }
}
