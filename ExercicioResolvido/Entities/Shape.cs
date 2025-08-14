using ExercicioResolvido.Entities.Enums;

namespace ExercicioResolvido.Entities;

public abstract class Shape
{
    public Colors Color { get; set; }

    
    
    protected Shape(Colors color)
    {
        Color = color;
    }

    public abstract double Area();
}