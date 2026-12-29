using System;

namespace SmartDeliverySystem
{
    // ExpressShipment (adds ExtraFee, overrides EstimatedCost & PrintShipment)
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;
        public decimal ExtraFee
        {
            get => _extraFee;
            set => _extraFee = value >= 0 ? value : 0;
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee           : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }
    }
}