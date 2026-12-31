using System;

class EmployeeQ2
{
    private int id;
    private string name;
    private double salary;

    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public double Salary
    {
        get { return salary; }
        set
        {
            if (value >= 0)
                salary = value;
            else
                Console.WriteLine("Salary cannot be negative.");
        }
    }

    public void Display()
    {
        Console.WriteLine("Employee ID : " + Id);
        Console.WriteLine("Name        : " + Name);
        Console.WriteLine("Salary      : " + Salary);
    }
}

class Question2
{
    public static void Run()
    {
        EmployeeQ2 emp = new EmployeeQ2();

        emp.Id = 101;
        emp.Name = "Jonash Chataut";
        emp.Salary = 50000;

        emp.Display();
    }
}
