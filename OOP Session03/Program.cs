using System;

namespace SmartDeliverySystem
{
    // 10. Main() Checklist
    internal class Program
    {
        static void Main(string[] args)
        {
            // a. Create a Driver
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

            // b. Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            // c. Assign the Driver to the DeliveryCenter
            center.Driver = driver;

            DeliveryAddress defaultAddress = new DeliveryAddress("10 Tahrir St", "Cairo", "11511");

            // d, e, f. Create one of each shipment type
            StandardShipment std = new StandardShipment("SH001", "Laptop", 3, 80, defaultAddress);
            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2, 60, defaultAddress, 30);
            InternationalShipment intl = new InternationalShipment("SH003", "Television", 8, 120, defaultAddress, "Germany", 100);

            // g. Add all shipments to the DeliveryCenter
            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(intl);

            // h. Print all shipments using PrintAllShipments()
            center.PrintAllShipments();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment
            Console.WriteLine("\nPrinting Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(std);
            DeliveryHelper.PrintShipmentDetails(exp);
            DeliveryHelper.PrintShipmentDetails(intl);

            // j. Demonstrate both versions of UpdateWeight()
            Console.WriteLine("\nUpdating Weight.");
            Console.WriteLine($"Original Weight: {std.Weight} KG");
            std.UpdateWeight(5);
            Console.WriteLine($"Updated Weight: {std.Weight} KG");
            std.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {std.Weight} KG");

            // k. Build a Shipment[] holding mixed types and print all of them in a loop
            Console.WriteLine("\nPrinting Using Shipment[]");
            Shipment[] mixedShipments = new Shipment[] { std, exp, intl };
            foreach (Shipment s in mixedShipments)
            {
                s.PrintShipment();
            }

            // l. Demonstrate the sealed class and sealed method
            Console.WriteLine("\nDemonstrating Sealed Class & Sealed Method:");
            CompletedShipment completed = new CompletedShipment("SH004", "Documents", 1, 50, defaultAddress);
            Console.WriteLine($"Completed Shipment Created: {completed.TrackingCode} (Sealed Class - cannot be inherited).");

            PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment("SH005", "Medical Kit", 4, 200, defaultAddress, "France", 150);
            priorityIntl.GenerateCustomsReport();
        }
    }
}