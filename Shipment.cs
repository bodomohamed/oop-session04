
using System;

namespace Assignment8
{
    public abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        // TrackingCode: Read Only
        public string TrackingCode
        {
            get { return trackingCode; }
        }

        // Description: Read / Write with validation
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        // Weight: Read / Write with validation
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        // DeliveryFee: Public Getter, Private Setter
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        // Abstract Property
        public abstract decimal EstimatedCost { get; }

        // Constructor 1
        public Shipment(string trackingCode)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)
                ? "Unknown"
                : trackingCode;

            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;
        }

        // Constructor 2
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)
                ? "Unknown"
                : trackingCode;

            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            Destination = default;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Update Delivery Fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Abstract Method
        public abstract void PrintShipment();

        // Overloading
        public void WeightUpdate(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void WeightUpdate(decimal newWeight, decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;

            if (newWeight > 0)
                Weight = newWeight;
        }
    }
}
