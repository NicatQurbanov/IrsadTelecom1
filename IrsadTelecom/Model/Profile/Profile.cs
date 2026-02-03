using System;
using System.Collections.Generic;
using System.Text;

namespace IrsadTelecom
{
    public class Profile(string nickname)
    {
        public string Nickname { get; set; } = nickname;
    }
}
