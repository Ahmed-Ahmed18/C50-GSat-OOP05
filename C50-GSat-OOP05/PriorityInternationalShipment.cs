using C50_GSat_OOP02;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP03
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationcountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination, destinationcountry, customsFee)
        {
        }
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report....");
            base.GenerateCustomsReport();
            Console.WriteLine("Priority Processing");

        }
    }
}
