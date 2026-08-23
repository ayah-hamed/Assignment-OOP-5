using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_OOP
{
    // chnaged it to class >changing it to ref type for copying demon.
    public class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        //constructor 
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        //Methods

        public string GetFullAddress()
        {
            return $"{City}, {Street}, Building {BuildingNumber}";
        }

    }
}
