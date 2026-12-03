using System;
using VectorShapes.Models;

 namespace VectorShapes.Models.Shapes
{
    public abstract class ShapeBase
    {
        public Point2D Position {get; set;}
        public abstract string Name { get; }
        public string FillColor { get; set; } = "#3498DB";
        public abstract double CalculateArea();
    }
}