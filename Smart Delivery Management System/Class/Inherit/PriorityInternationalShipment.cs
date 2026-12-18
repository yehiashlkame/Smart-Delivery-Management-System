using Smart_Delivery_Management_System.Struct;
using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Class.Inherit
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description,int weight, decimal deliveryFee, DeliveryAddress destination,string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination,destinationCountry, customsFee)
        {

        }
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Generating Priority Customs Report...");
        }
    }
}
