using System;
using System.Collections.Generic;
using System.Text;

namespace oop_5
{


    public class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;

        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        public DeliveryCenter(string name)
        {
            CenterName = name;
            shipments = new Shipment[20];
            count = 0;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= shipments.Length)
                return false;

            shipments[count] = shipment;
            count++;
            return true;
        }

        public bool RemoveShipment(string code)
        {
            int i;

            for (i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == code)
                {
                    int j;

                    for (j = i; j < count - 1; j++)
                        shipments[j] = shipments[j + 1];

                    shipments[count - 1] = null;
                    count--;

                    return true;
                }
            }

            return false;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < count)
                    shipments[index] = value;
            }
        }

        public Shipment this[string code]
        {
            get
            {
                int i;

                for (i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == code)
                        return shipments[i];
                }

                return null;
            }
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(CenterName);
            Console.WriteLine("==========================================");

            if (Driver != null)
                Console.WriteLine("Driver : " + Driver.FullName);

            int i;

            for (i = 0; i < count; i++)
            {
                Console.WriteLine("------------------------------------------");
                shipments[i].PrintShipment();
            }
        }

        public void PrintTrackingStatuses()
        {
            int i;

            for (i = 0; i < count; i++)
            {
                ITrackable trackableShipment = shipments[i];
                Console.WriteLine(trackableShipment.GetTrackingStatus());
            }
        }
    }
}