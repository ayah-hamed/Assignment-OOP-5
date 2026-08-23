
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    public sealed class CompletedShipment : Shipment
    {
        // Constructor chaining 
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        // new >> implements the abstract EstimatedCost property
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        // Overrides the abstract PrintShipment method
        public override void PrintShipment()
        {
            Console.WriteLine("\n===== Completed Shipment =====");

            // Prints the common shipment information
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight}");
            Console.WriteLine($"Delivery Fee : {DeliveryFee}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }
}
