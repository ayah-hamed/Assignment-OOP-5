using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    //  Utility class >>  can't create Obj from it
    public static class DeliveryUtilities
    {

        // prints a separtor line 
        public static void PrintSeparator()
        {
            Console.WriteLine(
                "==========================================");
        }

        // Prints the system title using the separator method.
        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("Delivery Center");
            PrintSeparator();
        }
    }
}
