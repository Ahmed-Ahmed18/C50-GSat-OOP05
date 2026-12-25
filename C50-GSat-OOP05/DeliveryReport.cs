using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP04
{
    internal class DeliveryReport
    {
        static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine($"The Shipment Status is : {shipment}......");
        }
        static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"The Insurance Cost is : {shipment} EGP");
        }
    }
}
