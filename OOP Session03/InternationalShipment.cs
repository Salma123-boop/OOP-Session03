using System;

namespace SmartDeliverySystem
{
    // InternationalShipment (adds DestinationCountry & CustomsFee, overrides EstimatedCost & PrintShipment)
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set => _destinationCountry = !string.IsNullOrWhiteSpace(value) ? value : "Unknown";
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set => _customsFee = value >= 0 ? value : 0;
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        // 9. Virtual method to be sealed in PriorityInternationalShipment
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report generated for {DestinationCountry} (Fee: {CustomsFee} EGP).");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");
            base.PrintShipment();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }
    }
}