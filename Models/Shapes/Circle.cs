using System;
using VectorShapes.Models;

namespace VectorShapes.Models.Shapes;
public class Circle : ShapeBase
{
    public double Radius {get; set;}
    //public override string Name {get => }
    public Circle(Point2D position, string name, string cl, double radius) : base(position, name, cl)
    {
        Radius = radius < 0 ? 0 : radius;
    }
    public override double CalculateArea() => Math.PI * Radius * Radius;
}