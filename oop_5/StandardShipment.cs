using System;
using System.Collections.Generic;
using System.Text;

namespace oop_5
{


    public class StandardShipment : Shipment
    {
        public StandardShipment(string code, string details, decimal weight,
            decimal fee, DeliveryAddress address)
            : base(code, details, weight, fee, address)
        {
            SetTrackingStatus("Ready");
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine(GetBasicInformation());
        }
    }

}