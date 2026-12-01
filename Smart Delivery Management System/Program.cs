using Smart_Delivery_Management_System.Struct;

namespace Smart_Delivery_Management_System
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Smart Delivery Management System");
            #region Q1
            //a) struct is a value type , modifying the copy does not affect the original variable
            //b) class is a reference type , modifying the copy affects the original variable
            #endregion
            //---------------------------------------------------------
            #region Q2
            //a) >
            // fields are declared as public
            // any one can modify the fields without any control
            // no data validation to prevent invalid values

            //b) Encapsulation , Controlled Access , Data Validation
            #endregion
            //---------------------------------------------------------
            #region Q3

            //DeliveryAddress deliveryAddress = new DeliveryAddress("Cairo", "Tahrir", 15);

            //DeliveryAddress deliveryAddress2 = deliveryAddress;

            //deliveryAddress2.City = "Giza";

            //Console.WriteLine(deliveryAddress.City);
            //Console.WriteLine(deliveryAddress2.City);

            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter data for Shipment {i + 1}");

                Console.WriteLine("Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.WriteLine("Description: ");
                string description = Console.ReadLine();

                Console.WriteLine("Weight: ");
                int weight = int.Parse(Console.ReadLine());

                Console.WriteLine("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine());

                Console.WriteLine("City: ");
                string city = Console.ReadLine();

                Console.WriteLine("Street: ");
                string street = Console.ReadLine();

                Console.WriteLine("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);

                Shipment shipment = new Shipment(trackingCode,description,weight,deliveryFee,address);

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
            }


            Console.WriteLine("---All Shipments---");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
            }

            
            Console.WriteLine("Enter Tracking Code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("Shipment found: " + foundShipment.TrackingCode + " - " + foundShipment.Description);
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            
            Console.WriteLine("---Struct Copy Behavior---");

            DeliveryAddress address1 = center[0].Destination;

            DeliveryAddress address2 = address1;

            address2.BuildingNumber = 20;
            address2.Street = "Makram Ebeid Street";

            Console.WriteLine("Original Address: " + address1.GetFullAddress());

            Console.WriteLine("Copied Address: " + address2.GetFullAddress());
            #endregion
        }

    }
    
}
