using System;

abstract class EmployeeQ6
{
    public string Name;

    public EmployeeQ6(string name)
    {
        Name = name;
    }

    public abstract double CalculateSalary();

    public void Display()
    {
        Console.WriteLine("Employee Name: " + Name);
        Console.WriteLine("Salary       : " + CalculateSalary());
        Console.WriteLine();
    }
}

class FullTimeEmployeeQ6 : EmployeeQ6
{
    private double monthlySalary;

    public FullTimeEmployeeQ6(string name, double salary)
        : base(name)
    {
        monthlySalary = salary;
    }

    public override double CalculateSalary()
    {
        return monthlySalary;
    }
}

class PartTimeEmployeeQ6 : EmployeeQ6
{
    private double hours;
    private double ratePerHour;

    public PartTimeEmployeeQ6(string name, double hours, double rate)
        : base(name)
    {
        this.hours = hours;
        ratePerHour = rate;
    }

    public override double CalculateSalary()
    {
        return hours * ratePerHour;
    }
}

class Question6
{
    public static void Run()
    {
        EmployeeQ6 fullTime = new FullTimeEmployeeQ6("Ram", 50000);
        EmployeeQ6 partTime = new PartTimeEmployeeQ6("Shyam", 80, 500);

        fullTime.Display();
        partTime.Display();
    }
}
