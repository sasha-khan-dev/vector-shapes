namespace VectorShapes.Models;

public readonly record struct Point2D(double X, double Y)
{
    public Point2D Offset(double deltaX, double deltaY)
    {
        return new(X + deltaX, Y + deltaY);
    }
    public override string ToString() => $"Point x {X}, y {Y}";
}