using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VectorShapes.Models.Shapes;

namespace VectorShapes.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<ShapeBase> ShapesInList {get;} //Список фигур на холсте

    [ObservableProperty]
    private int _selectedShapeIndex; // 0 - Круг; 1 - Квадрат
    [ObservableProperty]
    private string? _size = "60";    // Размер фигуры
    [ObservableProperty]
    private string? _coordX = "100";   // X
    [ObservableProperty]
    private string? _coordY = "100";   // Y
    [ObservableProperty]
    private string _shapeName = string.Empty;  // Имя
    [ObservableProperty]
    private string _fillColor = "#3498DB";   // Цвет
    [ObservableProperty]
    private string _errorMessage = string.Empty;  // Текст ошибки, если заполнены не все поля
    [RelayCommand]
    private void CreateShape()
    {
        
        if (double.TryParse(Size, out double number))  // Проверка размера
        {
            if(number <= 0) {
                ErrorMessage = "Размер должен быть положительным";
                return;
            }
        }
        else
        {
            ErrorMessage = "Должно быть число";
                return;
        }
        if(double.TryParse(CoordX, out double Xout))  // Проверка координаты X
        {
            if(Xout <= 0) {
                ErrorMessage = "Размер должен быть положительным";
                return;
            }
        }
        else
        {
            ErrorMessage = "Должно быть число";
                return;
        }
        if(double.TryParse(CoordY, out double Yout))  // Проверка координаты Y
        {
            if(Yout <= 0) {
                ErrorMessage = "Размер должен быть положительным";
                return;
            }
        }
        else
        {
            ErrorMessage = "Должно быть число";
                return;
        } 
        if(string.IsNullOrWhiteSpace(ShapeName))  // Проверка имени
        {
            ErrorMessage = "Введите имя";
            return;
        }
        if(string.IsNullOrWhiteSpace(FillColor))
        {
            ErrorMessage = "Введите цвет";
            return;
        }

        ErrorMessage = "Все нормально";

    }
}
