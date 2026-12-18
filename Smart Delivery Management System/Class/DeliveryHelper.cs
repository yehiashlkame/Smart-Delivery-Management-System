using Smart_Delivery_Management_System.Class.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Class
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }



    }
}
