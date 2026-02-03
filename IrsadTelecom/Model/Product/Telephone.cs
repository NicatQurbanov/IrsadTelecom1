using System;
using System.Collections.Generic;
using System.Text;

namespace IrsadTelecom
{
    public class Telephone(string brand, string model, decimal price, string IMEI) : Product(brand, model, price)
    {
        public string IMEI { get; set; } = IMEI;
    }
}
