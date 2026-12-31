using System;

class PersonQ8
{
    public string Name;
    public int Age;
}

class AddressQ8
{
    public string City;
    public string Country;

    public void DisplayAddress()
    {
        Console.WriteLine("City   : " + City);
        Console.WriteLine("Country: " + Country);
    }
}

class StudentQ8 : PersonQ8
{
    public int RollNo;
    public AddressQ8 Address;

    public void Display()
    {
        Console.WriteLine("Student Information");
        Console.WriteLine("-------------------");
        Console.WriteLine("Name   : " + Name);
        Console.WriteLine("Age    : " + Age);
        Console.WriteLine("Roll No: " + RollNo);

        Console.WriteLine("Address:");
        Address.DisplayAddress();
    }
}

class Question8
{
    public static void Run()
    {
        AddressQ8 address = new AddressQ8();
        address.City = "Kathmandu";
        address.Country = "Nepal";

        StudentQ8 student = new StudentQ8();
        student.Name = "Jonash";
        student.Age = 20;
        student.RollNo = 101;
        student.Address = address;

        student.Display();
    }
}
