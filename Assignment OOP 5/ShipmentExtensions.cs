using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    // staic contains ext. for shipment objects
    public static class ShipmentExtensions
    {
        // returns summary of shipment
        public static string GetSummary(this Shipment shipment)
        {
            // gets tracking number thru ITrackable
            string trackingStatus = shipment is ITrackable trackable ?
                trackable.GetTrackingStatus() : "Tracking Not Available";
            
            return $"{shipment.TrackingCode} | " +
                $"{shipment.GetType().Name} | " +
                $"{shipment.Weight} KG | " +
                $"{trackingStatus}";
        }

        //return T when shipment tracking is delivered
        public static bool IsDelivered(this Shipment shipment)
        {
            // Check shipment supports>> ITrackable interface.
            if (shipment is ITrackable trackable)
            {
                // The InternationalShipment status contains the word Delivered.
                return trackable.GetTrackingStatus()
                    .Contains("Delivered");
            }

            return false;
        }

    }
}
