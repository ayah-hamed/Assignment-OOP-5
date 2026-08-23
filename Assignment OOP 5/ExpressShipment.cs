using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    // inherits from Shipment and implements 2 interfaces

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; set; }

        //ctor chainning + extrafee param
        public ExpressShipment(
            string trackingCode, string description,decimal weight,
            decimal deliveryFee,DeliveryAddress destination,decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee >= 0)
            {
                ExtraFee = extraFee;
            }
            else
            {
                ExtraFee = 0;
            }
        }

        // new >> override abstract EstimatedCost (adds ExtraFee)
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }


        // overrides PrintShipment from Shipment (parent)
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }


        //// this is a method from ITrackable >> commented this not needed 
        // It will use the inherited method from Shipment.Tracking
        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} is Out for Delivery.";
        //}

        // method from IInsurable (8% of EstimatedCost)
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
