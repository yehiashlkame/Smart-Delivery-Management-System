using Smart_Delivery_Management_System.Class.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Class
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance is : {shipment.CalculateInsurance()} EGP");
        }
    }
}
