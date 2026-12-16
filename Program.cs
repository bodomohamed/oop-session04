using Assignment8;

namespace Assignment8;

internal class Program
{
    static void Main(string[] args)
    {
        #region Part 01 : Theoretical Questions
        //Q01
        // a) Abstraction: The process of hiding the implementation details and showing only the essential features of an object
        // It allows focusing on what an object does rather than how it does it
        // b) Because it allows developers to create complex systems by breaking them down into simpler, more manageable components

        //Q02
        // a) Abstract Class: Can have both abstract and concrete methods, can have fields, can provide default implementations, supports inheritance
        //    Interface: Can only have abstract methods, cannot have fields, can provide default implementations for methods , supports multiple inheritance
        // b) Interfaces are used to define a contract that unrelated classes can implement
        // c) One class can implement multiple interfaces, but can inherit from only one abstract class
        #endregion


        #region Part 02 : Practical
        //Smart Delivery Management System 


        DeliveryCenter center = new DeliveryCenter();

        Console.WriteLine("Enter Delivery Center Name: ");
        center.CenterName = Console.ReadLine();

        Console.WriteLine("Create Standard Shipment");

        Console.WriteLine("Enter Tracking Code: ");
        string standardCode = Console.ReadLine();

        StandardShipment standard = new StandardShipment(standardCode);

        standard.Description = "Laptop";

        Console.WriteLine("Enter Standard Shipment Weight: ");
        standard.Weight = decimal.Parse(Console.ReadLine());

        standard.Destination = ReadAddress();

        Console.WriteLine(" Create Express Shipment");

        Console.WriteLine("Enter Tracking Code: ");
        string expressCode = Console.ReadLine();

        ExpressShipment express = new ExpressShipment(expressCode, 30);

        Console.WriteLine("Enter Express Description: ");
        express.Description = Console.ReadLine();

        Console.WriteLine("Enter Express Weight: ");
        express.Weight = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Enter Express Delivery Fee: ");
        decimal expressFee = decimal.Parse(Console.ReadLine());
        express.UpdateDeliveryFee(expressFee);

        express.Destination = ReadAddress();

        Console.WriteLine("Enter Extra Fees: ");
        express.ExtraFees = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Create International Shipment");

        Console.WriteLine("Enter Tracking Code: ");
        string internationalCode = Console.ReadLine();

        Console.WriteLine("Enter Destination Country: ");
        string country = Console.ReadLine();

        Console.WriteLine("Enter Customs Fee: ");
        decimal customsFee = decimal.Parse(Console.ReadLine());

        InternationalShipment international =
            new InternationalShipment(internationalCode, country, customsFee);

        Console.WriteLine("Enter International Description: ");
        international.Description = Console.ReadLine();

        Console.WriteLine("Enter International Weight: ");
        international.Weight = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Enter International Delivery Fee: ");
        decimal internationalFee = decimal.Parse(Console.ReadLine());
        international.UpdateDeliveryFee(internationalFee);

        international.Destination = ReadAddress();

        

        Console.WriteLine(" Add Shipments ");

        Console.WriteLine(center.AddShipment(standard)
            ? "Standard Shipment Added Successfully."
            : "Could Not Add Standard Shipment.");

        Console.WriteLine(center.AddShipment(express)
            ? "Express Shipment Added Successfully."
            : "Could Not Add Express Shipment.");

        Console.WriteLine(center.AddShipment(international)
            ? "International Shipment Added Successfully."
            : "Could Not Add International Shipment.");


        Console.WriteLine(" All Shipment Details");

        center.PrintAllShipments();

        

        Console.WriteLine(" Tracking Statuses From Delivery Center ");

        center.PrintTrackingStatuses();

        Console.WriteLine("Insurance Costs From Delivery Center ");

        center.PrintInsuranceCosts();


        Console.WriteLine("ITrackable Interface Polymorphism");

        ITrackable[] trackableShipments =
        {
                standard,
                express,
                international
            };

        DeliveryReport report = new DeliveryReport();

        foreach (ITrackable shipment in trackableShipments)
        {
            report.PrintShipment(shipment);
        }

        Console.WriteLine("IInsurable Interface Polymorphism ");

        IInsurable[] insurableShipments =
        {
                standard,
                express,
                international
            };

        foreach (IInsurable shipment in insurableShipments)
        {
            report.PrintInsurance(shipment);
        }


        Console.WriteLine(" International Customs Report ");

        international.GenerateCustomsReport();


        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

    }

    // Read a DeliveryAddress from the user.
    static DeliveryAddress ReadAddress()
    {
        Console.WriteLine("Enter City: ");
        string city = Console.ReadLine();

        Console.WriteLine("Enter Street: ");
        string street = Console.ReadLine();

        Console.WriteLine("Enter Building Number: ");
        int buildingNumber = int.Parse(Console.ReadLine());

        return new DeliveryAddress(city, street, buildingNumber);
    }




        #endregion
}

