using Assignment_OOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            // Dynamic binding
            // runs the correct PrintShipment overridem depending on the real shipment type.
            shipment.PrintShipment();
        }
    }
}