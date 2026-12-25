using C50_GSat_OOP04;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {

        private string destinationCountry;
        public decimal CustomsFee { get; set; }
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
                else
                {
                    Console.WriteLine("invalid country");
                }
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight*5) + CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationcountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationcountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine("Tracking Code:" + TrackingCode);
            Console.WriteLine("Description:" + Description);
            Console.WriteLine("Weight:" + Weight);
            Console.WriteLine("Delivery Fee:" + DeliveryFee);
            Console.WriteLine("Estimated Cost:" + EstimatedCost);
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine($"Custom Fee: {CustomsFee}");
        }
        public override void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Custom Fee : " + CustomsFee);
        }

        public string GetTrackingStatus()
        {
            return $"the{TrackingCode} is Delivered";
        }

        public decimal CalculateInsurance()
        {
            Console.Write("International Shipment Insurance: ");
            return EstimatedCost * .012m;
        }
    }
}
