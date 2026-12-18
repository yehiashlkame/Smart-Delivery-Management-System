using Smart_Delivery_Management_System.Class.Abstract;
using Smart_Delivery_Management_System.Class.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Class
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                {
                    return null;
                }

                return shipments[index];
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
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

        private string centerName;

        public DeliveryCenter(string CenterName/*, Driver driver*/)
        {
            centerName = CenterName;
            //Driver = driver;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }
        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {

                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();

                }

            }
        }

        public Driver Driver { get; set; }



        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    ITrackable trackable = (ITrackable)shipments[i];
                    Console.WriteLine();
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }


    }
}
