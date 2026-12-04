
using VectorShapes.Models.Shapes;
using VectorShapes.ViewModels.Shapes;

namespace VectorShapes.ViewModels.Shapes;
public class CircleViewModel : ShapeViewModel
{
    private readonly Circle _circle;

    public CircleViewModel(Circle circle) : base(circle)
    {
        _circle = circle;
    }
    public double Diameter => _circle.Radius * 2;
    
}