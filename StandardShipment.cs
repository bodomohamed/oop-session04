
using System;

namespace Assignment8
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
        }

        // Calculate Estimated Cost
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // Calculate Insurance: 5%
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        // Tracking Status
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        // Print Shipment Details
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }
    }
}
