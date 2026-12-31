using System;

class Question1
{
    public static void Run()
    {
        int[,] marks = new int[5, 3];
        int total;

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("Enter marks of Student " + (i + 1));

            total = 0;

            for (int j = 0; j < 3; j++)
            {
                Console.Write("Subject " + (j + 1) + ": ");
                marks[i, j] = Convert.ToInt32(Console.ReadLine());
                total += marks[i, j];
            }

            Console.WriteLine("Total = " + total);
            Console.WriteLine("Average = " + (double)total / 3);
            Console.WriteLine();
        }

        Console.WriteLine("Marks of all students:");

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Student " + (i + 1) + ": ");

            for (int j = 0; j < 3; j++)
            {
                Console.Write(marks[i, j] + " ");
            }

            Console.WriteLine();
        }
    }
}