using C50_GSat_OOP03;
using C50_GSat_OOP04;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] shipments;
        public Driver Driver { get; set; }
        public DeliveryCenter(string centerName,Driver driver)
        {
            CenterName = centerName;
            Driver = driver;
            shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                return default!;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingcode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingcode)
                    {
                        return shipment;
                    }
                }
                return default!;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;

        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == trackingCode && shipments[i] != null)
                {
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[shipments.Length - 1] = null!;
                    return true;
                }
            }
            return false;

        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"Delivery Center:{CenterName} ");
            Console.WriteLine("===============================");
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("-------------------------------------");
                }

            }
        }

        public void PrintTrackingStatuses(ITrackable[] shipments)
        {
            foreach (ITrackable shipment in shipments)
            {
             if(shipment != null)
                    Console.WriteLine(shipment.GetTrackingStatus());
            }

        }

        public void PrintShipmentInsurance(IInsurable[] shipments)
        {
            foreach (IInsurable shipment in shipments)
            {
                if (shipment != null)
                    Console.WriteLine(shipment.CalculateInsurance());
            }

        }

    }
}
