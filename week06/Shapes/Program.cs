using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a list of shapes.
        List<Shape> shapes = new List<Shape>();

        // Create different types of shapes.
        Square square = new Square("Blue", 5);
        Rectangle rectangle = new Rectangle("Green", 8, 4);
        Circle circle = new Circle("Red", 3);

        // Add the shapes to the same list.
        shapes.Add(square);
        shapes.Add(rectangle);
        shapes.Add(circle);

        Console.WriteLine("================================");
        Console.WriteLine("       SHAPES AREA PROGRAM");
        Console.WriteLine("================================");
        Console.WriteLine();

        // Demonstrate runtime polymorphism.
        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = shape.GetArea();

            Console.WriteLine($"Color: {color}");
            Console.WriteLine($"Area: {area:F2}");
            Console.WriteLine();
        }

        Console.WriteLine("================================");
        Console.WriteLine("Program completed successfully.");
        Console.WriteLine("================================");
    }
}
