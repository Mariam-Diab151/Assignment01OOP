using Assignment01OOP;
using Assignment01OOP;
using Assignment01OOP;
using System;
namespace Assignment01OOP
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();
            // Read 3 Shipments
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("\nEnter shipment " + i + " data");
                Console.Write("Tracking code: ");
                string trackingCode = Console.ReadLine() ?? "";
                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";
                double weight;
                while (true)
                {
                    Console.Write("Weight: ");
                    if (double.TryParse(Console.ReadLine(), out weight)
                    && weight > 0)
                        break;
                    Console.WriteLine("Invalid weight.");
                }
                decimal deliveryFee;
                while (true)
                {
                    Console.Write("Delivery fee: ");
                    if (decimal.TryParse(Console.ReadLine(), out deliveryFee)
                    && deliveryFee > 0)
                        break;
                    Console.WriteLine("Invalid delivery fee.");
                }
                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";
                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";
                int buildingNumber;
                while (true)
                {
                    Console.Write("Building number: ");
                    if (int.TryParse(Console.ReadLine(), out buildingNumber))
                        break;
                    Console.WriteLine("Invalid building number.");
                }
                // Create Address
                DeliveryAddress address =
                new DeliveryAddress(city, street, buildingNumber);
                // Create Shipment
                Shipment shipment = new Shipment(
                trackingCode,
                description,
                weight,
                deliveryFee,
                address
                );
                // Add Shipment
                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                    shipment.PrintShipment();
                }
                else
                {
                    Console.WriteLine("Delivery Center is full.");
                }
            }
            // Struct Copy Test
            Console.WriteLine("\n--- Struct copy test ---");
            DeliveryAddress originalAddress =
            new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;
            Console.WriteLine("Original address: " +
            originalAddress.GetFullAddress());
            Console.WriteLine("Copied address: " +
            copiedAddress.GetFullAddress());
            Console.ReadKey();
        }
    }
}