using Smart_Delivery_Management_System.Class.Abstract;
using Smart_Delivery_Management_System.Class.Interface;
using Smart_Delivery_Management_System.Struct;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace Smart_Delivery_Management_System.Class.Inherit
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable 
    {
        public StandardShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            UpdateTrackingStatus("Ready");
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }



        //public override void PrintShipment()
        //{

        //    Console.WriteLine();
        //    Console.WriteLine("Standard Shipment");
        //    Console.WriteLine();

        //    base.PrintShipment();
        //    Console.WriteLine("----------------------------------");
        //}

        public override void PrintShipment()
        {
            Console.WriteLine();
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();

            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight}");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee}");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost}");
            //Console.WriteLine($"Destination         : {Destination.GetFullAddress()}");

            Console.WriteLine();
            Console.WriteLine("----------------------------------");
        }

        //public StandardShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        //{
        //    UpdateTrackingStatus("Ready");
        //}



        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }


        public override Shipment CopyShipment()
        {
            return new StandardShipment(TrackingCode,Description,Weight,DeliveryFee,Destination);
        }
       

    }
}
