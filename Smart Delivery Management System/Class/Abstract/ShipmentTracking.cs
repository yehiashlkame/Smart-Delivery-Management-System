using Smart_Delivery_Management_System.Class.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Class.Abstract
{
    internal abstract partial class Shipment : ITrackable
    {
        private string trackingStatus;

        public string GetTrackingStatus()
        {
            return trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            trackingStatus = newStatus;

            OnTrackingStatusChanged(newStatus);
        }

       
    }

}
