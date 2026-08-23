using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{

    // second part of partial shipment class
    public abstract partial class Shipment
    {
        public string TrackingStatus { get; private set; } = "Not Started!";

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            // Updates current status only when a valid value is provided.
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;

                // Calls the partial method after the status changes.
                OnTrackingStatusChanged(newStatus);
            }
        }

        // Declares a partial method that runs when tracking status changes.
        partial void OnTrackingStatusChanged(string newStatus);

        // Implements the partial method in this part of Shipment.
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine(
                $"Tracking status changed to: {newStatus}");
        }
    }
}
