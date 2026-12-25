using C50_GSat_OOP02;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP03
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails (Shipment shipment)
        {
            shipment.PrintShipment();
            Console.WriteLine("---------------------------");
        }

    }
}
