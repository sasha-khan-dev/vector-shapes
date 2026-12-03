using System;
using VectorShapes.Models;

 namespace VectorShapes.Models.Shapes
{
    public abstract class ShapeBase
    {
        public Point2D Position {get; set;}
        public string Name { get; } 
        public string FillColor { get; set; }
        public abstract double CalculateArea();
        protected ShapeBase(Point2D position, string name, string cl)
        {
            Position = position;
            Name = name;
            FillColor = cl;
        }
    }
}