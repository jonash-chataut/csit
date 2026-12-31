using System;

class CommandLine
{
    static void Main(string[] args)
    {
        Console.WriteLine("Command Line Arguments:");

        foreach (string arg in args)
        {
            Console.WriteLine(arg);
        }
    }
}