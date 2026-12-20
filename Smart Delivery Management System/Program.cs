using Smart_Delivery_Management_System.Class;
using Smart_Delivery_Management_System.Class.Abstract;
using Smart_Delivery_Management_System.Class.Inherit;
using Smart_Delivery_Management_System.Class.Interface;
using Smart_Delivery_Management_System.Struct;

namespace Smart_Delivery_Management_System
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("==================================");
            Console.WriteLine("Smart Delivery Management System");
            Console.WriteLine("==================================");

            #region Theoretical Questions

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
            //a) class is a reference type, struct is a value type.
            //b) classes support inheritance and are more suitable for managing complex data and large applications.
            #endregion
            //---------------------------------------------------------
            #region Q4
            //a) class Shipment is parent
            //b) class ExpressShipment is child
            //c) class ExpressShipment inherited Tracking code
            //d) Inheritance allows code reusability, reduces code duplication, and makes code easier to maintain.
            #endregion
            //---------------------------------------------------------
            #region Q5
            //a) >
            // Method Overloading : Same method name with different parameters
            // Method Overriding  : Redefining a parent class method in a child class using override

            //b) >
            // Static Binding     : The method call is resolved at compile time
            // Dynamic Binding    : The method call is resolved at runtime based on the actual object type
            #endregion
            //---------------------------------------------------------
            #region Q6
            //a) sealed class prevents other classes from inheriting from it

            //b) >
            // Sealed Class  : Prevents inheritance
            // Sealed Method : Prevents further overriding in derived classes

            //c) No sealed methods cannot be overridden again because sealed keyword prevents further overriding
            #endregion
            //---------------------------------------------------------
            #region Q7
            //a) Abstraction is hiding unnecessary details and showing only essential features
            //b) Abstraction is one of the four pillars of OOP because it reduces complexity
            // and makes the code easier to understand and maintain
            #endregion
            //---------------------------------------------------------
            #region Q8
            //a) Abstract Class can contain fields, constructors, and implemented methods
            // Interface defines a contract that classes must implement

            //b) When we need to define common behavior for different classes
            // without forcing them to inherit from the same base class

            //c) A class cannot inherit from multiple abstract classes
            // but it can implement multiple interfaces
            #endregion
            //---------------------------------------------------------
            #region Q9
            //a) Assigning one object variable to another copies the reference so both variables refer to the same object

            //b) No assigning one object to another does not create new object it only copies the reference

            //c) Object Copying : Creates a new object with copied data
            //   Reference Copy : Copies the reference both variables point to the same object
            #endregion
            //---------------------------------------------------------
            #region Q10
            //a) Shallow Copy creates new object and copies the values of its fields

            //b) Deep Copy creates new object and creates new copies of its referencetype members

            //c) Referencetype members share the same referenced objects

            //d) Referencetype members have separate objects from the original

            //e) Deep Copy safer when objects contain referencetype members and we need to modify the copy without affecting the original
            #endregion
            //---------------------------------------------------------
            #region Q11
            //a) Static Field belongs to the class itself Instance Field belongs to each object separately

            //b) Static Method belongs to the class and can be called without creating an objectNo, it cannot directly access instance members

            //c) Static Constructor initializes static membersIt executes automatically once before the class is first used

            //d) Static Class contains only static members No cant create an object from a static class
            #endregion
            //---------------------------------------------------------
            #region Q12
            //a) Extension Method allows adding new methods to an existing type without modifying its original code

            //b) this keyword must be used in the first parameter

            //c) Extension Methods must be declared inside a static class

            //d) No, Extension Methods cannot directly access private membersof the class they extend
            #endregion
            //---------------------------------------------------------
            #region Q13
            //a) Partial Class allows splitting one class into multiple files

            //b) To organize code make it easier to maintain and separate different parts of a class

            //c) Partial Method is a method declared inside a partial class and its implementation can be written in another part

            //d) If partial method has no implementation its declaration and calls are removed during compilation
            #endregion
            #endregion

            #region Practical

            #region Q3

            //DeliveryAddress deliveryAddress = new DeliveryAddress("Cairo", "Tahrir", 15);

            //DeliveryAddress deliveryAddress2 = deliveryAddress;

            //deliveryAddress2.City = "Giza";

            //Console.WriteLine(deliveryAddress.City);
            //Console.WriteLine(deliveryAddress2.City);

            Console.WriteLine("Enter Center Name:");
                        string centerName = Console.ReadLine();
            
                        //Console.WriteLine("Enter Driver ID:");
                        //int driverId = int.Parse(Console.ReadLine());
            
                        //Console.WriteLine("Enter Driver Name:");
                        //string fullName = Console.ReadLine();
            
                        //Console.WriteLine("Enter Driver Phone:");
                        //int phoneNumber = int.Parse(Console.ReadLine());
            
                        //Driver driver = new Driver(driverId, fullName, phoneNumber);
            
                        DeliveryCenter center = new DeliveryCenter(centerName/* , driver*/);
            
                        Console.WriteLine($"Enter data for Standered Shipment");
            
                        Console.WriteLine("Tracking Code: ");
                        string trackingCode = Console.ReadLine();
            
                        Console.WriteLine("Description: ");
                        string description = Console.ReadLine();
            
                        Console.WriteLine("Weight: ");
                        int weight = int.Parse(Console.ReadLine());
            
                        Console.WriteLine("Delivery Fee: ");
                        decimal deliveryFee = decimal.Parse(Console.ReadLine());
            
                        //Console.WriteLine("City: ");
                        //string city = Console.ReadLine();
            
                        //Console.WriteLine("Street: ");
                        //string street = Console.ReadLine();
            
                        //Console.WriteLine("Building Number: ");
                        //int buildingNumber = int.Parse(Console.ReadLine());
            
                        DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir", 66);
            
                        StandardShipment standardShipment = new StandardShipment(trackingCode, description, weight, deliveryFee, address);
            
                        //center.AddShipment(standardShipment);
            
            
                        if (center.AddShipment(standardShipment))
                        {
                            Console.WriteLine("Shipment added successfully.");
                        }
            
                        
            
                        //-----------------------------------------------------------------------------
            
                        Console.WriteLine("Enter data for Express Shipment");
            
                        Console.WriteLine("Tracking Code: ");
                        trackingCode = Console.ReadLine();
            
                        Console.WriteLine("Description: ");
                        description = Console.ReadLine();
            
                        Console.WriteLine("Weight: ");
                        weight = int.Parse(Console.ReadLine());
            
                        Console.WriteLine("Delivery Fee: ");
                        deliveryFee = decimal.Parse(Console.ReadLine());
            
                        Console.WriteLine("Extra Fee: ");
                        decimal extraFee = decimal.Parse(Console.ReadLine());
            
                        //Console.WriteLine("City: ");
                        //city = Console.ReadLine();
            
                        //Console.WriteLine("Street: ");
                        //street = Console.ReadLine();
            
                        //Console.WriteLine("Building Number: ");
                        //buildingNumber = int.Parse(Console.ReadLine());
            
            
                        address = new DeliveryAddress("Cairo", "Tahrir", 66);
            
                        ExpressShipment expressShipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, address, extraFee);
            
                        //center.AddShipment(expressShipment);
            
                        if (center.AddShipment(expressShipment))
                        {
                            Console.WriteLine("Shipment added successfully.");
                        }
            
            
                        //---------------------------------------------------------------------------------------
            
                        Console.WriteLine("Enter data for International Shipment");
            
                        Console.WriteLine("Tracking Code: ");
                        trackingCode = Console.ReadLine();
            
                        Console.WriteLine("Description: ");
                        description = Console.ReadLine();
            
                        Console.WriteLine("Weight: ");
                        weight = int.Parse(Console.ReadLine());
            
                        Console.WriteLine("Delivery Fee: ");
                        deliveryFee = decimal.Parse(Console.ReadLine());
            
                        //Console.WriteLine("City: ");
                        //city = Console.ReadLine();
            
                        //Console.WriteLine("Street: ");
                        //street = Console.ReadLine();
            
                        //Console.WriteLine("Building Number: ");
                        //buildingNumber = int.Parse(Console.ReadLine());
            
                        Console.WriteLine("Destination Country: ");
                        string destinationCountry = Console.ReadLine();
            
                        Console.WriteLine("Customs Fee: ");
                        decimal customsFee = decimal.Parse(Console.ReadLine());
            
                        address = new DeliveryAddress("Cairo", "Tahrir", 66);
            
                        InternationalShipment internationalShipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, address, destinationCountry, customsFee);
            
                        //center.AddShipment(internationalShipment);
            
                        if (center.AddShipment(internationalShipment))
                        {
                            Console.WriteLine("Shipment added successfully.");
                        }


            //---------------------------------------------------------------------------------------

            //Console.WriteLine("---All Shipments---");




            Console.WriteLine();
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Smart Delivery Management System");
            //Console.WriteLine($"Delivery center : {centerName}");
            Console.WriteLine("----------------------------------");

            //////////////////////////////////////////////////////////////////////////////////

            Console.WriteLine();
            Console.WriteLine("Shipment System Initialized");
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Creating Shipments...");
            Console.WriteLine("----------------------------------");
            //DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();
            Shipment shipment_1 = new StandardShipment("SH001", "Laptop", 3, 100,new DeliveryAddress("Cairo", "Tahir", 10));
            Console.WriteLine("Standard Shipment Created");

            Shipment shipment_2 = new ExpressShipment("SH002", "Phone", 2, 150, new DeliveryAddress("Giza", "Main Street", 20),100);

            Console.WriteLine("Express Shipment Created");

            Shipment shipment_3 = new InternationalShipment("SH003", "TV", 1, 200, new DeliveryAddress("Germany", "Test street", 5),"Germany" , 120);

            Console.WriteLine("International Shipment Created");
            //DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            ///////////////////////////////////////////////////////////////////////////////////

            Console.WriteLine("----------------------------------");
            Console.WriteLine("Object Copying");
            Console.WriteLine("----------------------------------");
            Console.WriteLine();
            DeliveryAddress address_ = new DeliveryAddress("Cairo", "Nasr Street", 10);

            Shipment shipment1 = new StandardShipment("SH001", "Laptop", 5, 100, address_);

            Shipment shipment2 = shipment1;

            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");
            Console.WriteLine();

            ///////////////////////////////////////////////////////////////////////
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("----------------------------------");
            Console.WriteLine();
            DeliveryAddress address__ = new DeliveryAddress("Cairo", "Nasr Street", 10);

            Shipment shipment3 = new StandardShipment("SH001", "Laptop", 5, 100, address__);

            Shipment shipment4 = shipment3.ShallowCopy();

            Console.WriteLine($"Original Shipment Address : {shipment3.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shipment4.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            
            shipment4.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment3.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shipment4.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment3.Destination, shipment4.Destination)}");
            Console.WriteLine();



            ///////////////////////////////////////////////////////////////////////////////////
            Shipment shipment5 = new StandardShipment(trackingCode, description, weight, deliveryFee, address);

            Shipment shipment6 = shipment5.DeepCopy();

            Console.WriteLine("----------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("----------------------------------");
            Console.WriteLine();
            Console.WriteLine($"Original Address : {shipment5.Destination.City}");
            Console.WriteLine($"Copied Address   : {shipment6.Destination.City}");

            shipment6.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine("After changing copied address...");
            Console.WriteLine();
            Console.WriteLine($"Original Address : {shipment5.Destination.City}");
            Console.WriteLine($"Copied Address   : {shipment6.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment5.Destination, shipment6.Destination)}");
            Console.WriteLine();
            ///////////////////////////////////////////////////////////////////////////////
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Extension Methods");
            Console.WriteLine("----------------------------------");
            Console.WriteLine();
            
            Shipment shipmentS = new StandardShipment("SH001", "Laptop", 3, 100, new DeliveryAddress("Cairo", "Tahir", 10));
            Shipment shipmentE = new ExpressShipment("SH002", "Phone", 2, 150, new DeliveryAddress("Giza", "Main Street", 20), 100);
            Shipment shipmentI = new InternationalShipment("SH003", "TV", 8, 200, new DeliveryAddress("Germany", "Test street", 5), "Germany", 120);

            Console.WriteLine(shipmentS.GetSummary());
            Console.WriteLine(shipmentE.GetSummary());
            Console.WriteLine(shipmentI.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered : {shipmentS.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {shipmentI.IsDelivered()}");
            Console.WriteLine();
            //////////////////////////////////////////////////////////////////////////////////

            Console.WriteLine("----------------------------------");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("----------------------------------");
            
            Console.WriteLine();
            shipment2.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();
            

         /////////////////////////////////////////////////////////////////////

            Console.WriteLine("----------------------------------");
            Console.WriteLine("Static Utilities");
            Console.WriteLine("----------------------------------");
            Console.WriteLine();

            
            DeliveryUtilities.PrintSystemTitle();
            

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            ///////////////////////////////////////////////////////////////////////////////////////

            Console.WriteLine("----------------------------------");
            Console.WriteLine("Partial Method");
            Console.WriteLine("----------------------------------");

            Console.WriteLine();
            shipment2.UpdateTrackingStatus("Delivered");
            Console.WriteLine();
            ///////////////////////////////////////////////////////////////////////////////////////
            Console.WriteLine("----------------------------------");
            Console.WriteLine("Assignment Completed");
            Console.WriteLine("----------------------------------");
           



            // Assignment #4 -





            ////////////////////////////////////////////////////////////////////////////
            //Console.WriteLine();
            //Console.WriteLine($"Driver's Name : {driver.fullName}");
            //Console.WriteLine();
            //Console.WriteLine("----------------------------------");
            //for (int i = 0; i < 3; i++)
            //{
            //    center[i].PrintShipment();
            //}
            
            center.PrintAllShipments();
            
            Console.WriteLine();
                        Console.WriteLine("Tracking Status");
                        //Console.WriteLine();
                        center.PrintTrackingStatuses();
                        Console.WriteLine();
                        Console.WriteLine("----------------------------------");
                        Console.WriteLine();
                        Console.WriteLine("Insurance");
            
                        DeliveryReport report = new DeliveryReport();
                        Console.WriteLine();
                        report.PrintInsurance(standardShipment);
                        Console.WriteLine();
                        report.PrintInsurance(expressShipment);
                        Console.WriteLine();
                        report.PrintInsurance(internationalShipment);
                        Console.WriteLine();
                        Console.WriteLine("----------------------------------");
                        Console.WriteLine();
                        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
                        Console.WriteLine();
                        Console.WriteLine("----------------------------------");
            
                        //----------------------------------------------------
            //Console.WriteLine("Printing Using ITrackable[]");

            //ITrackable[] trackables ={standardShipment,expressShipment,internationalShipment };

            //foreach (ITrackable trackable in trackables)
            //{
            //    Console.WriteLine(trackable.GetTrackingStatus());
            //}
            //Console.WriteLine("Printing Using IInsurable[]");

            //IInsurable[] insurables ={standardShipment,expressShipment,internationalShipment};

            //foreach (IInsurable insurable in insurables)
            //{
            //    Console.WriteLine($"Insurance Cost: {insurable.CalculateInsurance()}");
            //}

            //Console.WriteLine("Enter Tracking Code to search: ");
            //string searchCode = Console.ReadLine();

            //Shipment foundShipment = center[searchCode];

            //if (foundShipment != null)
            //{
            //    Console.WriteLine("Shipment found: " + foundShipment.TrackingCode + " - " + foundShipment.Description);
            //}
            //else
            //{
            //    Console.WriteLine("Shipment not found.");
            //}

            //--------------------------------------------------------------------
            //Console.WriteLine("Printing Using DeliveryHelper");

            //DeliveryHelper.PrintShipmentDetails(standardShipment);
            //DeliveryHelper.PrintShipmentDetails(expressShipment);
            //DeliveryHelper.PrintShipmentDetails(internationalShipment);

            //Console.WriteLine("----------------------------------");

            //-------------------------------------------------------------------

            //Console.WriteLine("Updating Weight");

            //Console.WriteLine($"Original Weight     : {standardShipment.Weight}");

            //standardShipment.UpdateWeight(5);

            //Console.WriteLine($"Updated Weight      : {standardShipment.Weight}");

            //standardShipment.UpdateWeight(5, 5);

            //Console.WriteLine($"Updated Weight After Packing : {standardShipment.Weight}");

            //Console.WriteLine("----------------------------------");

            //------------------------------------------------------------------

            //Console.WriteLine("Printing Using Shipment[]");

            //Shipment[] shipments = {standardShipment,expressShipment,internationalShipment};

            //foreach (Shipment shipment in shipments)
            //{
            //    shipment.PrintShipment();
            //}

            //------------------------------------------------------------------

            //Console.WriteLine("Enter Tracking Code to remove: ");
            //                                    string removeCode = Console.ReadLine();

            //if (center.RemoveShipment(removeCode))
            //{
            //    Console.WriteLine("Shipment removed successfully.");
            //}
            //else
            //{
            //    Console.WriteLine("Shipment not found.");
            //}

            //Console.WriteLine("Remaining Shipments");

            //center.PrintAllShipments();


            //Console.WriteLine("---Struct Copy Behavior---");

            //DeliveryAddress address1 = center[0].Destination;

            //DeliveryAddress address2 = address1;

            //address2.BuildingNumber = 20;
            //address2.Street = "Makram Ebeid Street";

            //Console.WriteLine("Original Address: " + address1.GetFullAddress());

            //Console.WriteLine("Copied Address: " + address2.GetFullAddress());

            #endregion

            #endregion

        }

    }

}
