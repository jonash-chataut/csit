using System;

class Fibonacci
{
    public static void Run()
    {
        int first = 0, second = 1;

        Console.Write("Fibonacci Series: ");

        for (int i = 0; i < 10; i++)
        {
            Console.Write(first + " ");
            int next = first + second;
            first = second;
            second = next;
        }

        Console.WriteLine();
    }
}