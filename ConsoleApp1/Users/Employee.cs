using ConsoleApp1.Enums;

namespace ConsoleApp1.Users;

public class Employee(string firstName, string lastName, string department)
    : Person(firstName, lastName)
{
    public string Department { get; } = department;
    public override UserType Type => UserType.Employee;
}