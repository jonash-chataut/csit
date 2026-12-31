using System;

interface IShapeQ10
{
    double CalculateArea();
    void Display();
}

class CircleQ10 : IShapeQ10
{
    public double Radius { get; set; }

    public CircleQ10(double radius)
    {
        Radius = radius;
    }

    public double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }

    public void Display()
    {
        Console.WriteLine("Circle - Radius: " + Radius + ", Area: " + CalculateArea().ToString("F2"));
    }
}

class RectangleQ10 : IShapeQ10
{
    public double Length { get; set; }
    public double Width { get; set; }

    public RectangleQ10(double length, double width)
    {
        Length = length;
        Width = width;
    }

    public double CalculateArea()
    {
        return Length * Width;
    }

    public void Display()
    {
        Console.WriteLine("Rectangle - " + Length + "x" + Width + ", Area: " + CalculateArea().ToString("F2"));
    }
}

class Question10
{
    public static void Run()
    {
        IShapeQ10[] shapes = new IShapeQ10[]
        {
            new CircleQ10(7),
            new RectangleQ10(5, 10)
        };

        Console.WriteLine("Shapes and their areas:");
        Console.WriteLine("-----------------------");

        foreach (IShapeQ10 shape in shapes)
        {
            shape.Display();
        }
    }
}
