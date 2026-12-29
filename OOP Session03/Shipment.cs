using System;

namespace SmartDeliverySystem
{
    // 1. Updated Shipment Class (Base Class)
    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get => _trackingCode;
            set => _trackingCode = !string.IsNullOrWhiteSpace(value) ? value : "UNKNOWN";
        }

        public string Description
        {
            get => _description;
            set => _description = !string.IsNullOrWhiteSpace(value) ? value : "General Item";
        }

        public decimal Weight
        {
            get => _weight;
            set => _weight = value >= 0 ? value : 0;
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set => _deliveryFee = value >= 0 ? value : 0;
        }

        // Composition: Every Shipment owns a DeliveryAddress
        public DeliveryAddress Destination { get; set; }

        // Virtual property so derived classes can override calculation
        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

        // Constructor Overloading
        public Shipment() { }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee >= 0)
                DeliveryFee = newFee;
        }

        // Method Overloading: UpdateWeight() - Version 1
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight >= 0)
                Weight = newWeight;
        }

        // Method Overloading: UpdateWeight() - Version 2 (with extra packing weight)
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight >= 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        // Virtual method so every child class can override it
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
        }
    }
}