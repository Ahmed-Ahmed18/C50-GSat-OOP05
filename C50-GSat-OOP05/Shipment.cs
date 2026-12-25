using C50_GSat_OOP02;
using C50_GSat_OOP04;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP02
{
    internal abstract partial class Shipment 
    {
        private string trackingCode;
        private string description;

        private decimal weight;

        private decimal deliveryFee;
        public DeliveryAddress Destination { get; private set; }

        public static int TotalShipmentsCreated;

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }

            }
        }

        public string Description
        {
            get { return description; }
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
                if (value > 0)
                {
                    weight = (decimal)value;
                }

            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }

            }
        }


        public abstract decimal EstimatedCost { get;}


        public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress(default!, default!, default))
        {

        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;
        }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment Static Constructor Initialized!");

        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void UpdateWeight(decimal newWeight)
        {
            Console.WriteLine($"Orignal weigtt:{Weight}");

            if (newWeight > 0)
            {
                Weight = newWeight;
            }
            Console.WriteLine($"Orignal weigtt:{Weight}");
        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            Console.WriteLine($"Orignal weigtt:{Weight}");

            if (newWeight > 0 && extraPackingWeight >=0)
            {
                Weight = newWeight + extraPackingWeight;
            }
            Console.WriteLine($"Orignal weigtt:{Weight}");
        }


        public abstract void PrintShipment();

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Generating Customs Report...");
        }
        public Shipment CopyShipment()
        {
            return(Shipment)this.MemberwiseClone();
        }
        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City,Destination.Street,Destination.BuildingNumber);
            return copy;
        }
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking Status Changed to: {newStatus}");
        }

    }
}
