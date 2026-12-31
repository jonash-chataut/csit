using System;

class Question2
{
    public static void Run()
    {
        int[] arr = new int[10];

        int sum = 0;

        Console.WriteLine("Enter 10 integers:");

        for (int i = 0; i < 10; i++)
        {
            arr[i] = Convert.ToInt32(Console.ReadLine());
            sum += arr[i];
        }

        int largest = arr[0];
        int smallest = arr[0];

        for (int i = 1; i < 10; i++)
        {
            if (arr[i] > largest)
                largest = arr[i];

            if (arr[i] < smallest)
                smallest = arr[i];
        }

        Console.WriteLine("Largest = " + largest);
        Console.WriteLine("Smallest = " + smallest);
        Console.WriteLine("Sum = " + sum);
        Console.WriteLine("Average = " + (double)sum / 10);
    }
}