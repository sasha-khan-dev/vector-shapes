using System;
using VectorShapes.Models;

namespace VectorShapes.Models.Shapes;
public class Circle : ShapeBase
{
    public double Radius {get; set;}
    public override string Name => "Circle";
    public Circle(Point2D position, double radius)
    {
        Radius = radius < 0 ? 0 : radius;
        Position = position;

    }
    public override double CalculateArea() => Math.PI * Radius * Radius;
}