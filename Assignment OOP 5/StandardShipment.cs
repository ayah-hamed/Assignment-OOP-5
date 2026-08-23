using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    // inherits from Shipment and implements 2 interfaces
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        //ctor chainning from shipment ctor
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        //new >> override abstract estimated cost
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // overrides the PrintShipment from Shipment (parent).
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        //// this is a method from ITrackable >> commented this not needed 
        // standardshipment inherits from gettrackingstatus from shipment 
        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} is Ready.";
        //}

        // this is a method from IInsurance 

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

    }
}