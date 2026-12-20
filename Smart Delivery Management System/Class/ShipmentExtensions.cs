using Smart_Delivery_Management_System.Class.Abstract;
using Smart_Delivery_Management_System.Class.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Class
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            ITrackable trackable = (ITrackable)shipment;

            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {trackable.GetTrackingStatus()}";
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            ITrackable trackable = (ITrackable)shipment;

            return trackable.GetTrackingStatus() == "Delivered";
        }

       
    }
}
