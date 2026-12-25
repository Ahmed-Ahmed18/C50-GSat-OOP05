using C50_GSat_OOP04;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extrafee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extrafee;
        }

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0)
                    extraFee = value;
                else
                    Console.WriteLine("Extra Fee must be >= 0");

            }

        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public decimal CalculateInsurance()
        {
            Console.Write("Express Shipment Insurance: ");
            return EstimatedCost * .08m;
        }

        public string GetTrackingStatus()
        {
            return $"the{TrackingCode} is Out for Delivery";
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine("Tracking Code:" + TrackingCode);
            Console.WriteLine("Description:" + Description);
            Console.WriteLine("Weight:" + Weight);
            Console.WriteLine("Delivery Fee:" + DeliveryFee);
            Console.WriteLine("Estimated Cost:" + EstimatedCost); 
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }


    }
}
