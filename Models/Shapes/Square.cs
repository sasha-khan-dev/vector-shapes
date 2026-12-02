using System;
using VectorShapes.Models;

namespace VectorShapes.Models.Shapes;
public class Square : ShapeBase
{
    public override string Name => "Square";
    public double Side {get; set;}
    public Square(Point2D positionm, double side)
    {
        Side = side < 0 ? 0 : side;
        Position = positionm;
    }
    public override double CalculateArea() =>  Side * Side;
}