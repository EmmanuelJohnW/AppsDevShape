using System;

namespace conShape
{
    class Program
    {
        static void Main(string[] args)
        {
            // Square
            Square sq = new Square("Square", "Red", 4, 5.0);
            Console.WriteLine(sq);

            // Circle
            Circle ci = new Circle("Circle", "Blue", 0, 7.0);
            Console.WriteLine(ci);

            // Triangle
            Triangle tr = new Triangle("Triangle", "Green", 3, 6.0, 8.0, 45.0);
            Console.WriteLine(tr);

            Console.ReadKey();
        }
    }
}
