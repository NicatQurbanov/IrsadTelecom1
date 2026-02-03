using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace IrsadTelecom
{
    public class Admin(Menu menu, string nickname = "admin") : Profile(nickname)
    {
        public List<Product> Products { get; set; } = menu.ProductCtrl.Products;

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
                    Add();
                    break;
                case '2':
                    Update();
                    break;
                case '3':
                    Delete();
                    break;
                case '4':
                    Menu.Entry();
                    break;
            }
        }

        public void Add()
        {
            Console.WriteLine();
            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();
            switch(key.KeyChar)
            {
                case '1':
                    break;
                case '2':
                    break;
            }

            Console.WriteLine();
            string brand = Console.ReadLine();
            Console.WriteLine();
            string model = Console.ReadLine();
            Console.WriteLine();
            decimal.TryParse(Console.ReadLine(), out decimal price);
            Console.WriteLine();
            Return();
        }

        public void Update()
        {
            Return();
        }

        public void Delete()
        {
            Return();
        }

        private void Return()
        {
            Console.ReadLine();
            AdminMenu();
        }
    }
}
