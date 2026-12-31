using System;

class Question5
{
    public static void Run()
    {
        int[][] hours =
        {
            new int[]{8,8,7},
            new int[]{8,9,8,8},
            new int[]{6,7},
            new int[]{8,8,8,8,7}
        };

        int highest = 0;
        int employee = 0;

        for (int i = 0; i < hours.Length; i++)
        {
            int total = 0;

            foreach (int h in hours[i])
            {
                total += h;
            }

            Console.WriteLine("Employee " + (i + 1) + " Total Hours = " + total);

            if (total > highest)
            {
                highest = total;
                employee = i + 1;
            }
        }

        Console.WriteLine("Employee with Highest Hours: Employee " + employee);
    }
}