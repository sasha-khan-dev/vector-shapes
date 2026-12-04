// Файл: ViewModels/Shapes/ShapeViewModel.cs
using System;
using Avalonia.Media;
using VectorShapes.Models.Shapes;
using CommunityToolkit.Mvvm.ComponentModel;

namespace VectorShapes.ViewModels.Shapes;

public abstract class ShapeViewModel : ObservableObject
{
    public ShapeBase Model { get; }
    
    protected ShapeViewModel(ShapeBase model)
    {
        Model = model;
    }

    public double X => Model.Position.X;
    public double Y => Model.Position.Y;
    public string Name => Model.Name;
    public string FillColor => Model.FillColor; // Для модели
    public IBrush FillBrush => new SolidColorBrush(Color.Parse(Model.FillColor)); // Для ViewModel
}
