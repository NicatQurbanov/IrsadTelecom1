using System;
using System.Collections.Generic;
using System.Text;

namespace IrsadTelecom
{
    public class User(string nickname, Menu menu) : Profile(nickname, menu)
    {
        public Menu Menu { get; set; } = menu;

        public void UserMenu()
        {
            Console.Clear();
            Console.WriteLine("1. Show all products\n2. Show by:\n3. Return");

            ConsoleKeyInfo key = Console.ReadKey(); Console.WriteLine();
            
            switch(key.KeyChar)
            {
                case '1':
                    ShowProducts();
                    Return();
                    break;
                case '2':
                    ShowBy();
                    Return();
                    break;
                case '3':
                    Menu.Entry();
                    break;
            }
        }

        private void Return()
        {
            Console.ReadLine();
            UserMenu();
        }

        public void ShowBy()
        {
            Console.Clear();
            Console.WriteLine("1. Telephones\n2. Computers\n3. Return");

            ConsoleKeyInfo key = Console.ReadKey();

            switch (key.KeyChar)
            {
                case '1':
                    break;
                case '2':
                    break;
                case '3':
                    UserMenu();
                    break;
            }
        }
    }
}
