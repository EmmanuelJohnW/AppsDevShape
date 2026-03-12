using System;

namespace conShape
{
    internal class Shape
    {
        // 1 - Private Fields
        private string name;
        private string color;
        private int noSide;

        // 2 - Properties
        public string Name { get => name; set => name = value; }
        public string Color { get => color; set => color = value; }
        public int NoSide { get => noSide; set => noSide = value; }

        // 3 - Constructors
        public Shape() { }

        public Shape(string name, string color, int noSide)
        {
            this.Name = name;
            this.Color = color;
            this.NoSide = noSide;
        }

        // 4 - Methods
        public override string ToString()
        {
            return "\nName: " + this.Name +
                   "\nColor: " + this.Color +
                   "\nNo. of Sides: " + this.NoSide +
                   "\nArea of Shape: " + this.ComputeArea();
        }

        public virtual double ComputeArea()
        {
            return 0.0;
        }
    }
}
