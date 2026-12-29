using System;

namespace SmartDeliverySystem
{
    // 9. Sealed Method
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Sealed Customs Report for {DestinationCountry} (Fee: {CustomsFee} EGP).");
        }
    }
    // Note: Any class inheriting from PriorityInternationalShipment cannot override GenerateCustomsReport().
}