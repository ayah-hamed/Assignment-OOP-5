
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    public class DeliveryCenter
    {
        //Fields
        public string CenterName;
        //array to store shipments
        private Shipment[] shipments;
        //aggregation
        public Driver Driver { get; set; }

        //Constructor >> a driver can exist independantly from the Delivery center 
        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20]; //20 shipments
        }

        // Indexer >> allow me to access shipment using its index

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                //empty if index is inavlid
                return default;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        // String Indexer >> to search for a shipment using tracking code

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    //search if tracking code mawgood return it
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }

        // Add Shipment

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    //stores it fl makan el fady
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        // Removes a shipment using its tracking code
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = default;
                    return true;
                }
            }

            return false;
        }

        // Prints all stored shipments
        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine();
                }
            }
        }

        // new >> uses ITrackable to print tracking status of any shipment
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        // new >> uses IInsurable to print insurance cost of any shipment
        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance : {shipment.CalculateInsurance():F2} EGP");
        }

        // new >> loops through shipments and prints tracking status via ITrackable
        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i] is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
    }
}
