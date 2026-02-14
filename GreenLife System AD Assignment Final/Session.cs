using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenLife_System_AD_Assignment_Final
{
    internal class Session
    {
        // Logged in Customer (inherits from User)
        public static Customer LoggedCustomer = null;

        // Logged in Admin (inherits from User)
        public static Admin LoggedAdmin = null;

        // Cart
        public static List<CartItem> Cart = new List<CartItem>();
    }
}

