using Assignment_OOP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    
        public class PriorityInternationalShipment : InternationalShipment
        {
            // Constructor chaining and sends it to the InternationalShipment constructor.
            public PriorityInternationalShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination,
                string destinationCountry,
                decimal customsFee)
                : base(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    destination,
                    destinationCountry,
                    customsFee)
            {
            }

            // sealed override means replaces the inherited method,
            // cannot override this method again >> from inhrited classes.
            public sealed override void GenerateCustomsReport()
            {
                Console.WriteLine("\n===== Priority Customs Report =====");
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Destination Country: {DestinationCountry}");
                Console.WriteLine($"Customs Fee: {CustomsFee}");
                Console.WriteLine("Priority customs processing is required.");
            }
        }
    }