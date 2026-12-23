using System;
using System.Collections.Generic;
using System.Text;

namespace oop_5
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = "Shipment";

            if (shipment is StandardShipment)
                shipmentType = "Standard";
            else if (shipment is ExpressShipment)
                shipmentType = "Express";
            else if (shipment is InternationalShipment)
                shipmentType = "International";

            string status = shipment.GetTrackingStatus();
            status = status.Substring(status.IndexOf(" is ") + 4);
            status = status.TrimEnd('.');

            if (status == "Ready")
                status = "In Transit";

            return shipment.TrackingCode + " | " + shipmentType + " | " +
                   shipment.Weight + " KG | " + status;
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.GetTrackingStatus().EndsWith("is Delivered.");
        }
    }
}
