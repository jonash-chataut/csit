using System;

class PersonQ4
{
    public string Name;
    public int Age;

    public virtual void Display()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age : " + Age);
    }
}

class StudentQ4 : PersonQ4
{
    public int RollNo;

    public override void Display()
    {
        Console.WriteLine("Student Details");
        Console.WriteLine("----------------");
        Console.WriteLine("Name   : " + Name);
        Console.WriteLine("Age    : " + Age);
        Console.WriteLine("Roll No: " + RollNo);
        Console.WriteLine();
    }
}

class TeacherQ4 : PersonQ4
{
    public string Subject;

    public override void Display()
    {
        Console.WriteLine("Teacher Details");
        Console.WriteLine("----------------");
        Console.WriteLine("Name   : " + Name);
        Console.WriteLine("Age    : " + Age);
        Console.WriteLine("Subject: " + Subject);
        Console.WriteLine();
    }
}

class Question4
{
    public static void Run()
    {
        StudentQ4 student = new StudentQ4();
        student.Name = "Ram";
        student.Age = 20;
        student.RollNo = 101;

        TeacherQ4 teacher = new TeacherQ4();
        teacher.Name = "Hari";
        teacher.Age = 35;
        teacher.Subject = "C# Programming";

        student.Display();
        teacher.Display();
    }
}
