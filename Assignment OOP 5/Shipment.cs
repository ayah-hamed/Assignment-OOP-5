using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    //changed to abstract in oop4, added partial oop5
    public abstract partial class Shipment
    {
        //fields
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        // added this to track the totl number of shipment obj created
        // shared counter
        public static int TotalShipmentsCreated;

        //properties
        public string TrackingCode { 
            get { return trackingCode; } 
        }
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }

        }
        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0) weight = value;
                
         
            }

        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }
        public DeliveryAddress Destination { get; set; }

        //changed >> virtual 
        public abstract decimal EstimatedCost { get; }

        //changed to virtual and no implemenation
        public abstract void PrintShipment();
        //constructors 
        //con 1
        protected Shipment (string trackingCode)
        {
            this.trackingCode = "";
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;

            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            // increase counter everytime an obj is created
            TotalShipmentsCreated++;
        }

        //con 2
        protected Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            Destination = destination;
            // increase counter everytime an obj is created
            TotalShipmentsCreated++;
        }

        // static ctor 
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");

        }


        //Methodsss

        //new method returns counter shared 
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        // actual copy of obj >> keeps real child type
        public Shipment CopyShipment()
        {
            return (Shipment) MemberwiseClone();
        }

        // ShallowCopy
        public Shipment ShallowCopy() 
        {
        return (Shipment)(MemberwiseClone());
        }

        //DeepCopy
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            if(Destination != null)
            {
                copy.Destination = new DeliveryAddress(
               Destination.City, Destination.Street, Destination.BuildingNumber);
            }
           
            return copy;
        }


        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }

        // the below two >> expresses overloading 

        // updates the weight directly
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }
       
        // adds packing weight to the shipment weight
        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
            {
                Weight = newWeight + packingWeight;
            }
        }
     
    }
}

