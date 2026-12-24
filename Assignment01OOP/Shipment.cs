using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment01OOP
{
    public struct Shipment
    {
        // 1. Private Fields
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        // 2. Properties
        // TrackingCode
        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
        }
        // Description
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }
        // Weight
        public double Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        // DeliveryFee
        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }
        // Destination
        public DeliveryAddress Destination
        {
            get
            {
                return destination;
            }
            set
            {
                destination = value;
            }
        }
        // 3. EstimatedCost
        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (decimal)(Weight * 5);
            }
        }
        // 4. First Constructor
        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Tracking code cannot be empty.");
            }
            this.trackingCode = trackingCode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            destination = new DeliveryAddress(
            "Unknown",
            "Unknown",
            0
            );
        }
        // 5. Second Constructor
        public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException("Tracking code cannot be empty.");
            }
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Description cannot be empty.");
            }
            if (weight <= 0)
            {
                throw new ArgumentException("Weight must be greater than zero.");
            }
            if (deliveryFee <= 0)
            {
                throw new ArgumentException("Delivery fee must be greater than zero.");
            }
            this.trackingCode = trackingCode;
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            this.destination = destination;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }
        // 6. UpdateDeliveryFee Method
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        // 7. PrintShipment Method
        public void PrintShipment()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " kg");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
            Console.WriteLine("Destination: " +
            Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " +
            EstimatedCost + " EGP");
            Console.WriteLine("----------------------------");
        }
    }
}