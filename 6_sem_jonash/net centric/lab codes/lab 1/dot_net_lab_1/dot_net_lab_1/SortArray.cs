using System;

class SortArray
{
    public static void Run()
    {
        int[] arr = { 45, 12, 89, 5, 33 };

        Array.Sort(arr);

        Console.Write("Sorted Array: ");

        foreach (int n in arr)
            Console.Write(n + " ");

        Console.WriteLine();
    }
}