using System;

class CalculatorQ3
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }
}

class Question3
{
    public static void Run()
    {
        CalculatorQ3 calc = new CalculatorQ3();

        Console.WriteLine("Addition of two integers = " + calc.Add(10, 20));
        Console.WriteLine("Addition of three integers = " + calc.Add(10, 20, 30));
        Console.WriteLine("Addition of two double values = " + calc.Add(10.5, 20.5));
    }
}
