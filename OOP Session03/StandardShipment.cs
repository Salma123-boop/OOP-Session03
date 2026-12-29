using System;

namespace SmartDeliverySystem
{
    // StandardShipment (inherits EstimatedCost unmodified, overrides PrintShipment)
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment");
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }
    }
}