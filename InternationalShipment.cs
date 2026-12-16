
using System;

namespace Assignment8
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                destinationCountry = string.IsNullOrWhiteSpace(value)
                    ? "Invalid"
                    : value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                customsFee = (value >= 0) ? value : 0;
            }
        }

        public InternationalShipment(
            string trackingCode,
            string destinationCountry,
            decimal customsFee) : base(trackingCode)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // Calculate Estimated Cost
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        // Calculate Insurance: 12%
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        // Tracking Status
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        // Print Shipment Details
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }

        
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("International Customs Report");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }
    }
}
