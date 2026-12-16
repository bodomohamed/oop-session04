
using System;

namespace Assignment8
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFees;

        public decimal ExtraFees
        {
            get { return extraFees; }
            set
            {
                extraFees = (value >= 0) ? value : 0;
            }
        }

        public ExpressShipment(
            string trackingCode,
            decimal extraFees) : base(trackingCode)
        {
            ExtraFees = extraFees;
        }

        // Calculate Estimated Cost
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFees;
            }
        }

        // Calculate Insurance: 8%
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        // Tracking Status
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        // Print Shipment Details
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee: {ExtraFees} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }
    }
}
