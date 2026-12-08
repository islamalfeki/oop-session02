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
        }
    }
}
