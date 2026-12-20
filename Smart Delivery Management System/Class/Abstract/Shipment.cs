using Smart_Delivery_Management_System.Struct;
using System;
using System.Collections.Generic;
using System.Text;


namespace Smart_Delivery_Management_System.Class.Abstract
{
    internal abstract partial class Shipment
    {
        private string trackingCode;
        private string description;
        private int weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        private static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }


        //-----------------------------------------------------------

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
        }

        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("invalid");
                    //Console.WriteLine("invalid");
                    //return;
                }
                description = value;
            }
        }

        public int Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("invalid");
                    //Console.WriteLine("invalid");
                    //return;
                }
                weight = value;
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
                if (value <= 0)
                {
                    throw new ArgumentException("invalid");
                    //Console.WriteLine("invalid");
                    //return;
                }
                deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get
            {
                return destination;
            }
            set
            {
                destination = value;
            }
        }

        //public virtual decimal EstimatedCost
        //{
        //    get
        //    {
        //        return DeliveryFee + (Weight * 5);
        //    }

        //}

        public abstract decimal EstimatedCost { get; }


        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("invalid");
                //Console.WriteLine("invalid");
                //return;
            }
            this.trackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            destination = default;
        }

        public Shipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }



        //public virtual void PrintShipment()
        //{
        //    Console.WriteLine($"Tracking Code       : {TrackingCode}");
        //    Console.WriteLine($"Description         : {Description}");
        //    Console.WriteLine($"Weight:             : {Weight}");
        //    Console.WriteLine($"Delivery Fee        : {DeliveryFee}");
        //    Console.WriteLine($"Estimated Cost      : {EstimatedCost}");
        //    Console.WriteLine();
        //}

        public abstract void PrintShipment();



        //-------------------------------------------------------------

        public void UpdateWeight(int newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(int newWeight, int ExtraPackingWeight)
        {
            Weight = newWeight + ExtraPackingWeight;
        }


        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public virtual Shipment CopyShipment()
        {
            Shipment copy = (Shipment)MemberwiseClone();

            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();

            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        partial void OnTrackingStatusChanged(string newStatus);



    }
}
