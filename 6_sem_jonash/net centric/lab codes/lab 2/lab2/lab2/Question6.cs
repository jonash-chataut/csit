using System;

class eruestion6
{
    public static void Run()
    {
        string[] students = { "Ayush", "Jonash", "Mari" };

        string[][] subjects =
        {
            new string[]{"Math","English","Science"},
            new string[]{"Math","Computer","Physics","Chemistry"},
            new string[]{"English","Economics"}
        };

        Console.Write("Select student (0-2): ");
        int choice = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("\nSelected Student: " + students[choice]);

        Console.WriteLine("\nAll Subjects:");

        foreach (string s in subjects[choice])
        {
            Console.WriteLine(s);
        }

        Console.WriteLine("\nFirst Two Subjects:");

        foreach (string s in subjects[choice][..2])
        {
            Console.WriteLine(s);
        }

        Console.WriteLine("\nLast Subject:");
        Console.WriteLine(subjects[choice][^1]);

        Console.WriteLine("\nLast Two Subjects:");

        foreach (string s in subjects[choice][^2..])
        {
            Console.WriteLine(s);
        }
    }
}