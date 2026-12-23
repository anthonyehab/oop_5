using System;
using System.Collections.Generic;
using System.Text;

namespace oop_5
{

    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine("Insurance : " +
                shipment.CalculateInsurance().ToString("0.00") + " EGP");
        }
    }
}

   