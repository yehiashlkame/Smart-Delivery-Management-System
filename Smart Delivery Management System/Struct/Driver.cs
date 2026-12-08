using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Struct
{
    internal class Driver
    {
        public int driverId {  get; set; }

        public string fullName { get; set; }

        public int phoneNumber { get; set; }

        public Driver(int driverId, string fullName, int phoneNumber)
        {
            this.driverId = driverId;
            this.fullName = fullName;
            this.phoneNumber = phoneNumber;
        }
       
    }
}
