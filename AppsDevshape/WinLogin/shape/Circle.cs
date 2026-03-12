using System;

namespace conShape
{
    internal class Circle : Shape
    {
        // 1 - Private Fields
        private double radius;

        // 2 - Property
        public double Radius { get => radius; set => radius = value; }

        // 3 - Constructors
        public Circle() { }

        public Circle(string name, string color, int noSide, double radius)
        {
            base.Name = name;
            base.Color = color;
            base.NoSide = noSide;
            this.Radius = radius;
        }

        // 4 - Methods
        public override string ToString()
        {
            return "\nName: " + base.Name +
                   "\nColor: " + base.Color +
                   "\nNo. of Sides: " + base.NoSide +
                   "\nRadius: " + this.Radius +
                   "\nArea of the Circle: " + this.ComputeArea();
        }

        public override double ComputeArea()
        {
            return Math.PI * Math.Pow(this.Radius, 2);
        }
    }
}
