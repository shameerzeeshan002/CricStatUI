using System;
using System.Collections.Generic;
using System.Text;

namespace CricStatUI
{
    internal class Session
    {
        public static string Role = "";
        public static bool IsAdmin => Role == "Admin";
    }
}
