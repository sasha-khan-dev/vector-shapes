using System;
using VectorShapes.Models;

 namespace VectorShapes.Models.Shapes
{
    public abstract class ShapeBase
    {
        public Point2D Position {get; set;}
        public abstract string Name { get; }
        public abstract double CalculateArea();
    }
}