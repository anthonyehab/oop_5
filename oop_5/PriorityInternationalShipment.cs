using System;
using System.Collections.Generic;
using System.Text;

namespace oop_5
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string code, string details, decimal weight,
            decimal fee, DeliveryAddress address, string country, decimal customs)
            : base(code, details, weight, fee, address, country, customs)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority customs report for " + TrackingCode);
        }
    }

}
