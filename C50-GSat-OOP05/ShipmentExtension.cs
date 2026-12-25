using System;
using C50_GSat_OOP02;
using C50_GSat_OOP04;

namespace C50_GSat_OOP04
{
    internal static class ShipmentExtension
    {
        public static string GetSummary(this Shipment shipment)
        {
            string status = "Unknown";

            if (shipment is ITrackable trackable)
            {
                status = trackable.GetTrackingStatus();
            }

            return $"{shipment.TrackingCode} | {shipment.GetType().Name} | {shipment.Weight} KG | {status}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment is ITrackable trackable)
            {
                return trackable.GetTrackingStatus() == "Delivered";
            }

            return false;
        }
    }
}