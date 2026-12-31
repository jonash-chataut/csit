using System;

class ShapeQ5
{
    public virtual void CalculateArea()
    {
        Console.WriteLine("Area of shape");
    }
}

class CircleQ5 : ShapeQ5
{
    public double Radius;

    public CircleQ5(double radius)
    {
        Radius = radius;
    }

    public override void CalculateArea()
    {
        double area = Math.PI * Radius * Radius;
        Console.WriteLine("Area of Circle = " + area);
    }
}

class RectangleQ5 : ShapeQ5
{
    public double Length;
    public double Width;

    public RectangleQ5(double length, double width)
    {
        Length = length;
        Width = width;
    }

    public override void CalculateArea()
    {
        double area = Length * Width;
        Console.WriteLine("Area of Rectangle = " + area);
    }
}

class TriangleQ5 : ShapeQ5
{
    public double Base;
    public double Height;

    public TriangleQ5(double b, double h)
    {
        Base = b;
        Height = h;
    }

    public override void CalculateArea()
    {
        double area = 0.5 * Base * Height;
        Console.WriteLine("Area of Triangle = " + area);
    }
}

class Question5
{
    public static void Run()
    {
        ShapeQ5 circle = new CircleQ5(5);
        ShapeQ5 rectangle = new RectangleQ5(10, 5);
        ShapeQ5 triangle = new TriangleQ5(8, 6);

        circle.CalculateArea();
        rectangle.CalculateArea();
        triangle.CalculateArea();
    }
}
