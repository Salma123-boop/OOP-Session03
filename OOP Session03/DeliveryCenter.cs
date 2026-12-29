using System;

namespace SmartDeliverySystem
{
    // 6. Updated DeliveryCenter Class
    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        // Aggregation: Driver can exist independently of DeliveryCenter
        public Driver Driver { get; set; }

        private Shipment[] _shipments = new Shipment[20];
        private int _count = 0;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        // Indexer by integer index (from Assignment 01/02)
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _count)
                    return _shipments[index];
                return null;
            }
        }

        // Indexer by TrackingCode (from Assignment 01/02)
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_shipments[i].TrackingCode == trackingCode)
                        return _shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_count < _shipments.Length && shipment != null)
            {
                _shipments[_count++] = shipment;
                return true;
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }
                    _shipments[--_count] = null;
                    return true;
                }
            }
            return false;
        }

        // Dynamic Binding: No manual type-checking
        public void PrintAllShipments()
        {
            Console.WriteLine($"Delivery Center: {CenterName}");
            if (Driver != null)
                Console.WriteLine($"Driver: {Driver.FullName}");

            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
            }
        }
    }
}