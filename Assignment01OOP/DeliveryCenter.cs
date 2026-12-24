using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment01OOP
{
    public struct DeliveryCenter
    {
        // Private Fields
        private Shipment[] shipments;
        private int count;
        // Constructor
        public DeliveryCenter()
        {
            shipments = new Shipment[10];
            count = 0;
        }
        // AddShipment
        public bool AddShipment(Shipment shipment)
        {
            if (shipments == null)
            {
                shipments = new Shipment[10];
                count = 0;
            }
            if (count < shipments.Length)
            {
                shipments[count] = shipment;
                count++;
                return true;
            }
            return false;
        }
    }
}


