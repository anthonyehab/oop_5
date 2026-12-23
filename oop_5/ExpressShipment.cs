using System;
using System.Collections.Generic;
using System.Text;

namespace oop_5
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public ExpressShipment(string code, string details, decimal weight,
            decimal fee, DeliveryAddress address, decimal extra)
            : base(code, details, weight, fee, address)
        {
            extraFee = 0;

            if (extra >= 0)
                extraFee = extra;

            SetTrackingStatus("Out For Delivery");
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine(GetBasicInformation());
            Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
        }
    }
}
