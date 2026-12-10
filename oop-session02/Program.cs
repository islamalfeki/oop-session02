using oop_session02;
using oop_session02.DeliverySystem;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01

            /* a) What is the difference between a class and a struct?
             * 
             *            class             -          struct
             *      
             *    -> reference type         | -> value type
             *    -> stored in heap         | -> stored in stack
             *    -> copies reference       | -> copies value
             *    -> support inheritance    | -> don't support inheritance
             *    -> best for complex and   | -> best for small applications
             *       larg data              |            
             *      
             * b) Why are classes more suitable than structs for large applications?
             * 
             * classes are reference type  so object are stored in heap and passed by reference
             * classes copies reference so changes in one reference are seen everyWhere but structs copies the value.
             * classes support inheritance - structs does not support inheritance
             * 
             * 
             */

            #endregion

            #region Quesiton02
            /*
             * Consider the following code:
             * 
             * public class Shipment
             * {
             *     public string TrackingCode{ get; set; }
             * }
             * 
             * 
             * public class ExpressShipment : Shipment
             * {
             *    public decimal ExtraFee { get; set; }
             * }
             * 
             * a) Which class is the parent class? 
             * 
             *      Shipment class 
             * 
             * b) Which class is the child class?
             * 
             *      ExpressShipment class
             * 
             * c) What members are inherited by ExpressShipment?
             * 
             *      TrackingCode property
             *  
             * d) Why is inheritance better than duplicating the same code in multiple classes? 
             * 
             *      Duplicating the same code is not the right behavior for memory .
             *      inheritance lets common code be written once in base [parent] class and reused for all derived [childern] classes
             *      this reduce duplication and makes maintance like fix a bug or any change in one place
             *     
             * 
             */
            #endregion

            #region Smart Delivery Management System

            // 1. Create a DeliveryCenter. 
            //2.Read the center name from the user. 


            DeliveryCenter deliveryCenter = new DeliveryCenter();

            Console.WriteLine("Enter Delivery Center Name: ");
            deliveryCenter.CenterName = Console.ReadLine();
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=============================================================");
            Console.ResetColor();
            Console.WriteLine($"Delivery Center : {deliveryCenter.CenterName}  ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=============================================================");
            Console.ResetColor();
            Console.WriteLine();



            // 3. Create one StandardShipment. 
            // 4.Create one ExpressShipment. 
            // 5.Create one InternationalShipment. 
            // 6.Read all shipment data from the user. 
            // 7.Add the shipments to the delivery center. 
            Shipment standerdShipment = ReadStanderdShipment();

            if (deliveryCenter.AddShipment(standerdShipment))
                Console.WriteLine("\nShipment added successfully.\n");
            else
                Console.WriteLine("\nDelivery center is full.\n");

            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();


            Shipment expressShipment = ReadExpressShipment();
            if (deliveryCenter.AddShipment(expressShipment))
                Console.WriteLine("\nShipment added successfully.\n");
            else
                Console.WriteLine("\nDelivery center is full.\n");

            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();


            Shipment internationalShipment = ReadInternationalShipment();
            if (deliveryCenter.AddShipment(internationalShipment))
                Console.WriteLine("\nShipment added successfully.\n");
            else
                Console.WriteLine("\nDelivery center is full.\n");


            // 8. Print all shipments. 
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=============================================================");
            Console.ResetColor();
            Console.WriteLine("All Shipments");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=============================================================");
            Console.ResetColor();
            deliveryCenter.PrintAllShipments();
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();

            // 9. Search for a shipment using the existing tracking code indexer.
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Enter a Tracking Code to Search: ");
            Console.ResetColor();
            string code = Console.ReadLine();
            Console.WriteLine();
            Shipment found = deliveryCenter[code];

            if (found.TrackingCode != null)
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            else
                Console.WriteLine("Shipment not found");
            Console.WriteLine();
            Console.WriteLine("-----------------------------------------------");
            Console.WriteLine();

            // 10. Remove one shipment using its tracking code. 
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Enter a Tracking Code to Remove: ");
            Console.ResetColor();
            string codeToRemove = Console.ReadLine();
            Console.WriteLine();
            if (deliveryCenter.RemoveShipment(codeToRemove))
                Console.WriteLine("Shipment Removed Successfully");
            else
                Console.WriteLine("Shipment not found");

            // 11. Print the remaining shipments. 
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=============================================================");
            Console.ResetColor();
            Console.WriteLine("Remaining Shipments");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=============================================================");
            Console.ResetColor();
            Console.WriteLine();
            deliveryCenter.PrintAllShipments();


            #endregion
        }
        static Shipment ReadStanderdShipment()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Standerd Shipment");
            Console.WriteLine();
            Console.ResetColor();

            // Tracking code
            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();

            // description
            Console.Write("Description: ");
            string description = Console.ReadLine();

            // weight
            decimal weight;
            bool isParsed;

            do
            {
                Console.Write("Weight: ");
                isParsed = decimal.TryParse(Console.ReadLine(), out weight);
                if (!isParsed)
                    Console.WriteLine("Invalid Weight");

            } while (!isParsed);


            // delivery fee
            decimal deliveryFee;

            do
            {
                Console.Write("Delivery Fee: ");
                isParsed = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                if (!isParsed)
                    Console.WriteLine("Invalid Delivery Fee");

            } while (!isParsed);


            // delivery Address
            DeliveryAddress deliveryAddress = new DeliveryAddress();

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            int buildingNo;

            do
            {
                Console.Write("Building Number: ");
                isParsed = int.TryParse(Console.ReadLine(), out buildingNo);
                if (!isParsed)
                    Console.WriteLine("Invalid Building Number");
            } while (!isParsed);



            DeliveryAddress address = new DeliveryAddress(city, street, buildingNo);

            return new StandardShipment(trackingCode, description, weight, deliveryFee, address);
        }

        static Shipment ReadExpressShipment()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Express Shipment");
            Console.WriteLine();
            Console.ResetColor();

            // Tracking code
            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();

            // description
            Console.Write("Description: ");
            string description = Console.ReadLine();

            // weight
            decimal weight;
            bool isParsed;

            do
            {
                Console.Write("Weight: ");
                isParsed = decimal.TryParse(Console.ReadLine(), out weight);
                if (!isParsed)
                    Console.WriteLine("Invalid Weight");

            } while (!isParsed);


            // delivery fee
            decimal deliveryFee;

            do
            {
                Console.Write("Delivery Fee: ");
                isParsed = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                if (!isParsed)
                    Console.WriteLine("Invalid Delivery Fee");

            } while (!isParsed);

            // Extra Fee

            decimal extraFee;

            do
            {
                Console.Write("Extra Fee: ");
                isParsed = decimal.TryParse(Console.ReadLine(), out extraFee);
                if (!isParsed)
                    Console.WriteLine("Invalid Extra Fee");

            } while (!isParsed);


            // delivery Address
            DeliveryAddress deliveryAddress = new DeliveryAddress();

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            int buildingNo;

            do
            {
                Console.Write("Building Number: ");
                isParsed = int.TryParse(Console.ReadLine(), out buildingNo);
                if (!isParsed)
                    Console.WriteLine("Invalid Building Number");
            } while (!isParsed);



            DeliveryAddress address = new DeliveryAddress(city, street, buildingNo);

            return new ExpressShipment(trackingCode, description, weight, deliveryFee, address,extraFee);
        }

        static Shipment ReadInternationalShipment()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"International Shipment");
            Console.WriteLine();
            Console.ResetColor();

            // Tracking code
            Console.Write("Tracking Code: ");
            string trackingCode = Console.ReadLine();

            // description
            Console.Write("Description: ");
            string description = Console.ReadLine();

            // weight
            decimal weight;
            bool isParsed;

            do
            {
                Console.Write("Weight: ");
                isParsed = decimal.TryParse(Console.ReadLine(), out weight);
                if (!isParsed)
                    Console.WriteLine("Invalid Weight");

            } while (!isParsed);


            // delivery fee
            decimal deliveryFee;

            do
            {
                Console.Write("Delivery Fee: ");
                isParsed = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                if (!isParsed)
                    Console.WriteLine("Invalid Delivery Fee");

            } while (!isParsed);

            // Destination Country
            Console.Write("Destination Country : ");
            string destinationCountry = Console.ReadLine();

            // Customs Fee

            decimal customsFee;

            do
            {
                Console.Write("Customs Fee: ");
                isParsed = decimal.TryParse(Console.ReadLine(), out customsFee);
                if (!isParsed)
                    Console.WriteLine("Invalid Customs Fee");

            } while (!isParsed);


            // delivery Address
            DeliveryAddress deliveryAddress = new DeliveryAddress();

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            int buildingNo;

            do
            {
                Console.Write("Building Number: ");
                isParsed = int.TryParse(Console.ReadLine(), out buildingNo);
                if (!isParsed)
                    Console.WriteLine("Invalid Building Number");
            } while (!isParsed);



            DeliveryAddress address = new DeliveryAddress(city, street, buildingNo);

            return new InternationalShipment(trackingCode, description, weight, deliveryFee, address, destinationCountry , customsFee);
        }
    }
}
