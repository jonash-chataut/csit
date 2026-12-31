using System;

interface IPrintableQ7
{
    void Print();
}

class StudentQ7 : IPrintableQ7
{
    public void Print()
    {
        Console.WriteLine("Printing Student Information...");
    }
}

class EmployeeQ7 : IPrintableQ7
{
    public void Print()
    {
        Console.WriteLine("Printing Employee Information...");
    }
}

class BookQ7 : IPrintableQ7
{
    public void Print()
    {
        Console.WriteLine("Printing Book Information...");
    }
}

class Question7
{
    public static void Run()
    {
        IPrintableQ7 student = new StudentQ7();
        IPrintableQ7 employee = new EmployeeQ7();
        IPrintableQ7 book = new BookQ7();

        student.Print();
        employee.Print();
        book.Print();
    }
}
