using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    // inherits from Shipment and implements 2 interfaces
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsFee { get; set; }

        // ctor chaining from Shipment + country + customsFee
        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // new >> override abstract EstimatedCost (adds CustomsFee)
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        // overrides PrintShipment from Shipment (parent)
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }

        // method from ITrackable >> commented
        // It will use the inherited tracking system.
        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} has been Delivered.";
        //}

        // method from IInsurable (12% of EstimatedCost)
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        // virtual >> allows PriorityInternationalShipment to override this method
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("\n===== Customs Report =====");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee : {CustomsFee} EGP");
        }

    }
}
