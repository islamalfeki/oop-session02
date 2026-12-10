using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session02.DeliverySystem
{
    internal class DeliveryCenter
    {
        private string centerName;

        private Shipment[] Shipments = new Shipment[20] ;

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }


        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= Shipments.Length)
                {
                    return null;
                }
                else
                    return Shipments[index];
            }
            set
            {
                if (index < 0 || index >= Shipments.Length)
                    return;
                Shipments[index] = value;
            }
        }

        public  Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;
                for ( int i = 0 ; i < Shipments.Length ; i++)
                {
                    if (Shipments[i] != null && Shipments[i].TrackingCode == trackingCode)
                    {

                        return Shipments[i];
                    }
                }
              return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0 ;i < Shipments.Length; i++)
            {
                if (Shipments[i] == null)
                {
                    Shipments[i] = shipment;
                    return true;
                }

            }
            return false;

        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;
            for ( int i = 0 ; i<Shipments.Length; i++)
            {
                if (Shipments[i] != null && Shipments[i].TrackingCode == trackingCode)
                {
                    Shipments[i] = null;
                    return true;
                }
                   
            }
            return false;
                
        }


        public void PrintAllShipments()
        {
            for(int i = 0 ; i < Shipments.Length; i++)
            {
                if (Shipments[i] != null)
                {
                    Shipments[i].PrintShipment();
                    Console.WriteLine();
                }
            }
        }
    }   
}
