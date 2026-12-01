using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Struct
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[10];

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
    }
}
