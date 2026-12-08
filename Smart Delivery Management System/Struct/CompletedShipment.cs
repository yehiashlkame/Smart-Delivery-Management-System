using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Struct
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination) : base (trackingCode,description,weight,deliveryFee,destination)
        {

        }
    }
}
