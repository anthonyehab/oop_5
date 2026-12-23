using System;
using System.Collections.Generic;
using System.Text;

namespace oop_5
{
    public abstract partial class Shipment : ITrackable, IInsurable
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public string TrackingCode
        {
            get { return trackingCode; }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();

        public abstract decimal CalculateInsurance();

        protected Shipment(string code, string details, decimal shipmentWeight,
            decimal fee, DeliveryAddress address)
        {
            trackingCode = "Unknown";
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = address;

            if (!string.IsNullOrWhiteSpace(code))
                trackingCode = code;

            if (!string.IsNullOrWhiteSpace(details))
                description = details;

            if (shipmentWeight > 0)
                weight = shipmentWeight;

            if (fee > 0)
                deliveryFee = fee;

            TotalShipmentsCreated++;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        public Shipment CopyShipment()
        {
            Shipment copiedShipment = (Shipment)MemberwiseClone();
            TotalShipmentsCreated++;
            return copiedShipment;
        }

        public Shipment ShallowCopy()
        {
            Shipment copiedShipment = (Shipment)MemberwiseClone();
            TotalShipmentsCreated++;
            return copiedShipment;
        }

        public Shipment DeepCopy()
        {
            Shipment copiedShipment = (Shipment)MemberwiseClone();
            copiedShipment.Destination = Destination.CopyAddress();
            TotalShipmentsCreated++;
            return copiedShipment;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        protected string GetBasicInformation()
        {
            return "Tracking Code : " + TrackingCode + "\n" +
                   "Description   : " + Description + "\n" +
                   "Weight        : " + Weight + " KG\n" +
                   "Delivery Fee  : " + DeliveryFee + " EGP\n" +
                   "Destination   : " + Destination.GetFullAddress() + "\n" +
                   "Estimated Cost: " + EstimatedCost + " EGP";
        }

        partial void OnTrackingStatusChanged(string newStatus);
        private string trackingStatus;

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is " + trackingStatus + ".";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                trackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

        protected void SetTrackingStatus(string newStatus)
        {
            trackingStatus = newStatus;
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine("Tracking status changed to: " + newStatus);
        }
    }
}
