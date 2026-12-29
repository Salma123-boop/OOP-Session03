using System;

namespace SmartDeliverySystem
{
    // Value Object (Struct) from Assignment 01/02
    public struct DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }

        public DeliveryAddress(string street, string city, string postalCode)
        {
            Street = street;
            City = city;
            PostalCode = postalCode;
        }

        public override string ToString()
        {
            return $"{Street}, {City}, {PostalCode}";
        }
    }
}