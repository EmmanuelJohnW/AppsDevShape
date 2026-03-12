using System;

namespace conShape
{
    internal class Square : Shape
    {
        // 1 - Private Fields
        private double sideLength;

        // 2 - Property
        public double SideLength { get => sideLength; set => sideLength = value; }

        // 3 - Constructors
        public Square() { }

        public Square(string name, string color, int noSide, double sideLength)
        {
            base.Name = name;
            base.Color = color;
            base.NoSide = noSide;
            this.SideLength = sideLength;
        }

        // 4 - Methods
        public override string ToString()
        {
            return "\nName: " + base.Name +
                   "\nColor: " + base.Color +
                   "\nNo. of Sides: " + base.NoSide +
                   "\nLength of one side: " + this.SideLength +
                   "\nArea of the Square: " + this.ComputeArea();
        }

        public override double ComputeArea()
        {
            return Math.Pow(this.SideLength, 2);
        }
    }
}
