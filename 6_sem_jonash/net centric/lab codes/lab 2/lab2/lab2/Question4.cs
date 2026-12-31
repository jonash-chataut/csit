using System;

class Question4
{
    public static void Run()
    {
        int[,] marks =
        {
            {80,70,90},
            {75,85,80},
            {60,90,70},
            {88,76,92},
            {95,89,85}
        };

        int highest = 0;
        int subject = 0;

        for (int j = 0; j < 3; j++)
        {
            int total = 0;

            for (int i = 0; i < 5; i++)
            {
                total += marks[i, j];
            }

            Console.WriteLine("Subject " + (j + 1) + " Total = " + total);

            if (total > highest)
            {
                highest = total;
                subject = j + 1;
            }
        }

        Console.WriteLine("Highest Total Marks: Subject " + subject);
    }
}