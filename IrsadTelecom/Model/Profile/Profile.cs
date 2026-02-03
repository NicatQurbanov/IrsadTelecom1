using System;
using System.Collections.Generic;
using System.Text;

namespace IrsadTelecom
{
    public class Profile(string nickname, Menu menu)
    {
        public List<Product> Products { get; set; } = menu.ProductCtrl.Products;
        public string Nickname { get; set; } = nickname;

        public Menu menu { get; set; } = menu;


        public void ShowProducts()
        {
            Console.WriteLine("The list of products: ");

            foreach (var item in Products)
            {
                if (item is Computer computer)
                    Console.WriteLine($"{Products.IndexOf(item) + 1}\n" +
                        $"{item.GetType().Name}\nBrand: {computer.Brand}\nModel: {computer.Model}\nPrice: {computer.Price:C}\n" +
                        $"MACAddress: {computer.MACAddress}\n");
                else if (item is Telephone phone)
                    Console.WriteLine($"{Products.IndexOf(item) + 1}\n" +
                        $"{item.GetType().Name}\nBrand: {phone.Brand}\nModel: {phone.Model}\nPrice: {phone.Price:C}\n" +
                        $"IMEI: {phone.IMEI}\n");
            }
        }

        
    }
}
