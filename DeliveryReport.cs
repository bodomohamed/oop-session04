
using System;

namespace Assignment8
{
    public class DeliveryReport
    {
        // Print Tracking Status
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        // Print Insurance Cost
        public void PrintInsurance(IInsurable shipment)
        {
            decimal insurance = shipment.CalculateInsurance();

            string shipmentType = shipment switch
            {
                StandardShipment => "Standard Shipment",
                ExpressShipment => "Express Shipment",
                InternationalShipment => "International Shipment"
            };

            Console.WriteLine($"{shipmentType} Insurance : {insurance} EGP");
        }
    }
}
