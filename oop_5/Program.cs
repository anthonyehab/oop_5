namespace oop_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part_1

            #region question_1

            #region section_a

            //Both variables refer to the same object in memory.
            #endregion
            #region section_b
            //No It only copies the reference not the object itself
            #endregion
            #region section_c
            // Copying a reference means two variables point to the same object
            // Copying an object means creating a new object with the same data
            #endregion

            #endregion

            #region question_2
            #region section_a
            //A shallow copy creates a new object and copies its fields Reference type fields still point to the same objects

            #endregion

            #region section_b
            //A deep copy creates a new object and also creates copies of its referenced objects
            #endregion

            #region section_c
            //They still refer to the same objects as the original
            #endregion

            #region ssection_D
            //New separate objects are created for the reference type members
            #endregion

            #region section_e
            //When two shipments need different delivery addresses
            //deep copy is safer because changing one address will not affect the other shipment
            #endregion

            #endregion

            #region question_3

            #region section_a
            //A static field belongs to the class and is shared by all objects An instance field belongs to one object only

            #endregion

            #region section_b
            //A static method belongs to the class No, it cannot directly access instance members without creating or receiving an object.

            #endregion

            #region section_c

            //A static constructor initializes static data It runs automatically once before the class is used for the first time


            #endregion

            #region section_d
            ///A static class contains only static members. No, we cannot create an object from it
            #endregion


            #endregion

            #region question_4
            #region section_a

            //An extension method adds a new method to an existing class without changing its original code
            #endregion

            #region section_b
            //The this keyword
            #endregion

            #region section_c

            //Inside a static class, and the extension method itself must be static
            #endregion

            #region section_d
            //No It can access only public members of that class
            #endregion

            #endregion

            #region question_5

            #region section_a
            //A partial class is one class divided into multiple files using the partial keyword
            #endregion

            #region section_b
            //To organize the code and make large classes easier to read and maintain

            #endregion

            #region section_c

            //A partial method is declared in one part of a partial class and implemented in another part
            #endregion

            #region section_d
            //the compiler removes the method declaration and its calls
            #endregion

            #endregion

            #endregion

            DeliveryUtilities.PrintSystemTitle();

            Console.WriteLine("Enter Delivery Center Name:");
            string centerName = Console.ReadLine();

            Console.WriteLine("Enter Driver ID:");
            int driverId = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Driver Name:");
            string driverName = Console.ReadLine();

            Console.WriteLine("Enter Driver Phone:");
            string phone = Console.ReadLine();

            Driver driver = new Driver(driverId, driverName, phone);

            DeliveryCenter center = new DeliveryCenter(centerName);
            center.Driver = driver;

            Console.WriteLine("\nEnter Standard Shipment");
            StandardShipment standard = ReadStandardShipment();

            Console.WriteLine("\nEnter Express Shipment");
            ExpressShipment express = ReadExpressShipment();

            Console.WriteLine("\nEnter International Shipment");
            InternationalShipment international = ReadInternationalShipment();

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Total Shipments Created : " +
                Shipment.GetTotalShipmentsCreated());

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("All Shipments");
            center.PrintAllShipments();

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Object Copying");

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;

            Console.WriteLine("Original Shipment : " + shipment1.TrackingCode);
            Console.WriteLine("Assigned Shipment : " + shipment2.TrackingCode);

            Console.WriteLine("Same Object : " +
                object.ReferenceEquals(shipment1, shipment2));

            Shipment copiedShipment = shipment1.CopyShipment();

            Console.WriteLine("CopyShipment created a new object : " +
                !object.ReferenceEquals(shipment1, copiedShipment));

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Shallow Copy");

            Shipment shallowShipment = standard.ShallowCopy();

            Console.WriteLine("Original Shipment Address : " +
                standard.Destination.City);

            Console.WriteLine("Copied Shipment Address : " +
                shallowShipment.Destination.City);

            Console.WriteLine("Changing copied shipment address...");

            shallowShipment.Destination.City = "Giza";

            Console.WriteLine("Original Shipment Address : " +
                standard.Destination.City);

            Console.WriteLine("Copied Shipment Address : " +
                shallowShipment.Destination.City);

            Console.WriteLine("Same DeliveryAddress Object : " +
                object.ReferenceEquals(standard.Destination,
                    shallowShipment.Destination));

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Deep Copy");

            standard.Destination.City = "Cairo";

            Shipment deepShipment = standard.DeepCopy();

            Console.WriteLine("Original Shipment Address : " +
                standard.Destination.City);

            Console.WriteLine("Copied Shipment Address : " +
                deepShipment.Destination.City);

            Console.WriteLine("Changing copied shipment address...");

            deepShipment.Destination.City = "Giza";

            Console.WriteLine("Original Shipment Address : " +
                standard.Destination.City);

            Console.WriteLine("Copied Shipment Address : " +
                deepShipment.Destination.City);

            Console.WriteLine("Same DeliveryAddress Object : " +
                object.ReferenceEquals(standard.Destination,
                    deepShipment.Destination));

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Extension Methods");

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());

            Console.WriteLine("SH001 Is Delivered : " + standard.IsDelivered());
            Console.WriteLine("SH003 Is Delivered : " + international.IsDelivered());

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Tracking Status");

            standard.UpdateTrackingStatus("Out For Delivery");

            center.PrintTrackingStatuses();

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Insurance");

            DeliveryReport report = new DeliveryReport();

            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);

            ITrackable[] trackableShipments =
            {
            standard,
            express,
            international
        };

            Console.WriteLine("\nITrackable Array");

            int i;

            for (i = 0; i < trackableShipments.Length; i++)
                report.PrintShipment(trackableShipments[i]);

            IInsurable[] insurableShipments =
            {
            standard,
            express,
            international
        };

            Console.WriteLine("\nIInsurable Array");

            for (i = 0; i < insurableShipments.Length; i++)
                report.PrintInsurance(insurableShipments[i]);

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Partial Method");

            international.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Assignment Completed");

            DeliveryUtilities.PrintSeparator();

            Console.ReadKey();
        }

        static DeliveryAddress ReadAddress()
        {
            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            int building = Convert.ToInt32(Console.ReadLine());

            return new DeliveryAddress(city, street, building);
        }

        static StandardShipment ReadStandardShipment()
        {
            Console.Write("Tracking Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee = Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress address = ReadAddress();

            return new StandardShipment(code, description, weight, fee, address);
        }

        static ExpressShipment ReadExpressShipment()
        {
            Console.Write("Tracking Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee = Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress address = ReadAddress();

            Console.Write("Extra Fee: ");
            decimal extraFee = Convert.ToDecimal(Console.ReadLine());

            return new ExpressShipment(code, description, weight, fee,
                address, extraFee);
        }

        static InternationalShipment ReadInternationalShipment()
        {
            Console.Write("Tracking Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee = Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress address = ReadAddress();

            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = Convert.ToDecimal(Console.ReadLine());

            return new InternationalShipment(code, description, weight, fee,
                address, country, customsFee);
        }
    }

}
    
