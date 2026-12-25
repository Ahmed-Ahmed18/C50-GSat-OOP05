using C50_GSat_OOP04;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class StandardShipment : Shipment,ITrackable,IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public decimal CalculateInsurance()
        {
            Console.Write("Standard Shipment Insurance: ");
            return EstimatedCost * .05m;
        }

        public string GetTrackingStatus()
        {
            return $"the{TrackingCode} is Ready";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine("Tracking Code:" + TrackingCode);
            Console.WriteLine("Description:" + Description);
            Console.WriteLine("Weight:" + Weight);
            Console.WriteLine("Delivery Fee:" + DeliveryFee);
            Console.WriteLine("Estimated Cost:" + EstimatedCost);
        }

       
    }
}
