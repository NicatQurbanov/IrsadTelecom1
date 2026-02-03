using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace IrsadTelecom
{
    public class Admin(Menu menu, string nickname = "admin") : Profile(nickname, menu)
    {
        public List<Profile> Profiles { get; set; } = menu.ProfileCtrl.profiles;

        public Menu Menu { get; set; } = menu;

        public void AdminMenu()
        {
            Console.Clear();
            Console.WriteLine("1. Add Product\n2. Update Product\n3. Delete Product.\n4. Return");
            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();

            switch(key.KeyChar)
            {
                case '1':
                    AddMenu();
                    break;
                case '2':
                    UpdateMenu();
                    break;
                case '3':
                    ShowProducts();
                    Delete();
                    break;
                case '4':
                    Menu.Entry();
                    break;
            }
        }

        public void AddMenu()
        {
            Console.WriteLine("Type of product:\n1. Telephone\n2. Computer\n");
            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();

            Console.WriteLine("Brand: ");
            string brand = Console.ReadLine();

            Console.WriteLine("Model");
            string model = Console.ReadLine();

            Console.WriteLine("Price");
            decimal.TryParse(Console.ReadLine(), out decimal price);

            switch(key.KeyChar)
            {
                case '1':
                    Products.Add(new Telephone(brand, model, price, IMEI_MACChecker(key.KeyChar)));
                    break;
                case '2':
                    Products.Add(new Computer(brand, model, price, IMEI_MACChecker(key.KeyChar)));
                    break;
            }
            Console.WriteLine("Product added successfully!");
            Return();
        }

        public string IMEI_MACChecker(char key)
        {
            switch (key)
            {
                case '1':
                bool valid = false;
                string? IMEI = "";
                do
                {
                    Console.WriteLine($"IMEI: ");
                    IMEI = Console.ReadLine();
                    if (Regex.IsMatch(IMEI, @"^\d{15}$"))
                        valid = true;
                } while (!valid);
                return IMEI;
                case '2':
                    valid = false;
                    string? MAC = "";
                    do
                    {
                        Console.WriteLine($"MACAddress: ");
                        MAC = Console.ReadLine();
                        if (Regex.IsMatch(MAC, @"^([0-9A-Fa-f]{2}([-:])){5}[0-9A-Fa-f]{2}$"))
                            valid = true;
                    } while (!valid);
                    return MAC;
            }
            return null;
        } 

        public int ProductOperating(string operatingType)
        {
            ShowProducts();
            Console.WriteLine($"Choose a product's index you want to {operatingType}: ");
            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();
            int.TryParse(key.KeyChar.ToString(), out int index);
            return index - 1;
        }
        
        public void UpdateMenu()
        {
            Product current = Products[ProductOperating("update")];
            Console.Clear();
            ShowProduct(current);

            Console.WriteLine("Update by:\n1. Brand\n2. Model\n3. Price\n4. IMEI/MACAddress\n5. Return");
            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();

            switch(key.KeyChar)
            {
                case '1':
                    Console.Write("New Brand: ");
                    current.Brand = Console.ReadLine() ?? "";
                    break;
                case '2':
                    Console.Write("New Model: ");
                    current.Model = Console.ReadLine() ?? "";
                    break;
                case '3':
                    Console.Write("New Price: ");
                    decimal.TryParse(Console.ReadLine(), out decimal value);
                    current.Price = value;
                    break;
                case '4':
                    Console.Write("New IMEI/MAC: ");
                    CheckIMEIMAC(current);
                    break;
                case '5':
                    AdminMenu();
                    break;
            }
            Console.WriteLine("Item successfully updated!");
            Return();
        }

        public void CheckIMEIMAC(Product product)
        {
            bool valid = false;
            if (product is Computer computer)
            {
                string? MAC = "";
                do
                {
                    Console.WriteLine("MACAddress: \n");
                    MAC = Console.ReadLine();
                    valid = Regex.IsMatch(MAC, @"^([0-9A-Fa-f]{2}([-:])){5}[0-9A-Fa-f]{2}$");
                } while (!valid);
                computer.MACAddress = MAC;
            }
            else if (product is Telephone phone)
            {
                string? IMEI = "";
                do
                {
                    Console.WriteLine("IMEI: \n");
                    IMEI = Console.ReadLine();
                    valid = Regex.IsMatch(IMEI, @"^\d{15}$");
                } while (!valid);
                phone.IMEI = IMEI;
            }
        } 

        public void Delete()
        {
            Products.RemoveAt(ProductOperating("delete"));
            Console.WriteLine("Item successfully deleted!");
            Return();
        }

        public void ShowProduct(Product product)
        {
            if (product is Computer computer)
                Console.WriteLine($"{computer.GetType().Name}\n{computer.Brand}\n" +
                    $"{computer.Model}\n{computer.Price}\n{computer.MACAddress}");
            else if (product is Telephone phone)
                Console.WriteLine($"{phone.GetType().Name}\n{phone.Brand}\n" +
                    $"{phone.Model}\n{phone.Price}\n{phone.IMEI}");
        }

        private void Return()
        {
            Console.ReadLine();
            AdminMenu();
        }
    }
}
