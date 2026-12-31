using System;

class StudentQ1
{
    public int RollNo;
    public string Name;
    public string Department;

    public StudentQ1(int rollNo, string name, string department)
    {
        RollNo = rollNo;
        Name = name;
        Department = department;
    }

    public void Display()
    {
        Console.WriteLine("Roll No   : " + RollNo);
        Console.WriteLine("Name      : " + Name);
        Console.WriteLine("Department: " + Department);
        Console.WriteLine();
    }
}

class Question1
{
    public static void Run()
    {
        StudentQ1 s1 = new StudentQ1(1, "Ram", "BSc CSIT");
        StudentQ1 s2 = new StudentQ1(2, "Ayush", "BSc CSIT");
        StudentQ1 s3 = new StudentQ1(3, "Hari", "BSc CSIT");

        Console.WriteLine("Student Information");
        Console.WriteLine("-------------------");

        s1.Display();
        s2.Display();
        s3.Display();
    }
}
