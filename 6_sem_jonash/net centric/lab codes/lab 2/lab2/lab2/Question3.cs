using System;

class Question3
{
    public static void Run()
    {
        string[] students = { "Jonash", "Ayush", "Jona" };

        string[][] subjects =
        {
            new string[]{"Math","English"},
            new string[]{"Math","Science","Computer"},
            new string[]{"English"}
        };

        int max = subjects[0].Length;
        int index = 0;

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine(students[i] + ":");

            foreach (string sub in subjects[i])
            {
                Console.WriteLine(sub);
            }

            Console.WriteLine();

            if (subjects[i].Length > max)
            {
                max = subjects[i].Length;
                index = i;
            }
        }

        Console.WriteLine("Student with highest subjects: " + students[index]);
    }
}