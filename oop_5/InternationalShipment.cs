using System;
using System.Collections.Generic;
using System.Text;

namespace oop_5
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public InternationalShipment(string code, string details, decimal weight,
            decimal fee, DeliveryAddress address, string country, decimal customs)
            : base(code, details, weight, fee, address)
        {
            destinationCountry = "Unknown";
            customsFee = 0;

            if (!string.IsNullOrWhiteSpace(country))
                destinationCountry = country;

            if (customs >= 0)
                customsFee = customs;

            SetTrackingStatus("Delivered");
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine(GetBasicInformation());
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee         : " + CustomsFee + " EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs report for " + TrackingCode);
        }
    }

}
