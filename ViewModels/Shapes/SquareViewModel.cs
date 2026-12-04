using VectorShapes.Models.Shapes;
using VectorShapes.ViewModels.Shapes;

namespace VectorShapes.ViewModels.Shapes;
public class SquareViewModel : ShapeViewModel
{
    private readonly Square _square;

    public SquareViewModel(Square square) : base(square)
    {
        _square = square;
    }
    public double Side => _square.Side;
}