using ExercicioResolvido.Entities.Enums;

namespace ExercicioResolvido.Entities;

public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(Colors color, double radius) : base(color)
    {
        Radius = radius;
    }

    public override double Area()
    {
        return Math.PI * Math.Pow(Radius, 2.0);
    }
}