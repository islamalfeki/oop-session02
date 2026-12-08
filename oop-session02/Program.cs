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
        }
    }
}
