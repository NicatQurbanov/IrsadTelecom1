using System;
using System.Collections.Generic;
using System.Text;

namespace IrsadTelecom
{
    public class Menu(ProfileController profileController, ProductController productController)
    {
        public ProfileController ProfileCtrl { get; set; } = profileController;

        public ProductController ProductCtrl { get; set; } = productController;

        public Admin Admin { get; set; } 

        public User CurrentUser { get; set; }

        public void Entry()
        {
            Console.Clear();
            Console.WriteLine("Irsad Telecom");
            Console.WriteLine("1. Enter as user.\n2. Enter as admin\nOr Enter any key to exit.");
            
            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();

            switch (key.KeyChar)
            {
                case '1':
                    CurrentUser.UserMenu();
                    break;
                case '2':
                    Admin.AdminMenu();
                    break;
            }
        }
    }
}
