using System;

namespace conShape
{
    internal class Triangle : Shape
    {
        // 1 - Private Fields
        private double sideA;
        private double sideB;
        private double angle; // degrees

        // 2 - Properties
        public double SideA { get => sideA; set => sideA = value; }
        public double SideB { get => sideB; set => sideB = value; }
        public double Angle { get => angle; set => angle = value; }

        // 3 - Constructors
        public Triangle() { }

        public Triangle(string name, string color, int noSide, double sideA, double sideB, double angle)
        {
            base.Name = name;
            base.Color = color;
            base.NoSide = noSide;
            this.SideA = sideA;
            this.SideB = sideB;
            this.Angle = angle;
        }

        // 4 - Methods
        public override string ToString()
        {
            return "\nName: " + base.Name +
                   "\nColor: " + base.Color +
                   "\nNo. of Sides: " + base.NoSide +
                   "\nSide A: " + this.SideA +
                   "\nSide B: " + this.SideB +
                   "\nAngle (degrees): " + this.Angle +
                   "\nArea of the Triangle: " + this.ComputeArea();
        }

        public override double ComputeArea()
        {
            double radians = this.Angle * (Math.PI / 180.0);
            return 0.5 * this.SideA * this.SideB * Math.Sin(radians);
        }
    }
}
