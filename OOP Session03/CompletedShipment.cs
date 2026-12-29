using System;

namespace SmartDeliverySystem
{
    // 8. Sealed Class
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
    // Note: Trying to inherit from CompletedShipment (e.g., class Sub : CompletedShipment) will cause a compile-time error.
}