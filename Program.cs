namespace BroCodeClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // class = A bundle of related data and methods (code) that work together
            // Class = blueprint for creating objects (OOP)
            // Object = instance of a class
            // Constructor = special method that is called when an object is created

            /*
            Math.Round(3.14);
            Math.Abs(-3.14);
            Math.Max(3, 5);
            Math.Min(3, 5);
            Math.Pow(2, 3); // 2^3 = 8
            Math.Sqrt(16); // square root of 16 = 4
            Math.Ceiling(3.14); // rounds up to 4
            Math.Floor(3.14); // rounds down to 3
            Math.Truncate(3.14); // removes the decimal part, result is 3
            */

            Messages.Hello();
            Messages.Waiting();
            Messages.Goodbye();
            Console.WriteLine("Press any key to continue...");

            Console.ReadKey();
        }
    }

}
