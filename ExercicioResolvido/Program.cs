using System.Globalization;
using ExercicioResolvido.Entities;
using ExercicioResolvido.Entities.Enums;
using Rectangle = ExercicioResolvido.Entities.Rectangle;

namespace ExercicioResolvido
{
    public class Program
    {
        static void Main(string[] args)
        {
            
            List<Shape> shapes = new List<Shape>();
            
            
            Console.Write("Entre com o numero de formas: ");
            int n = int.Parse(Console.ReadLine()!);
            
            
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"Dados do #{i+1} Produto: ");

                Console.Write("Rectangle or Circle (r/c)? ");
                char chooseshape = char.Parse(Console.ReadLine()!);

                Console.Write("Color (Black/Blue/Red): ");
                
                Colors colorchoose = Enum.Parse<Colors>(Console.ReadLine()!);

                if (char.ToLower(chooseshape) == 'r')
                {
                    Console.Write("Width: ");
                    double width = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

                    Console.Write("Height: ");
                    double height = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
                    
                    shapes.Add(new Rectangle(width, height, colorchoose));
                }
                else if (char.ToLower(chooseshape) == 'c')
                {
                    Console.Write("Radius: ");
                    double radius = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
                    
                    shapes.Add(new Circle(colorchoose, radius));
                }

                Console.WriteLine();
            }

            Console.WriteLine("SHAPE AREAS:");
            foreach (Shape shape in shapes)
            {
                Console.WriteLine(shape.Area().ToString("F2", CultureInfo.InvariantCulture));
            }
        }
    }
}