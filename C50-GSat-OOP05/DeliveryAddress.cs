using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;

        }

        public void GetFullAddress()
        {
            Console.WriteLine($"city: {City}, street: {Street}, building number: {BuildingNumber}");
        }

    }
}
