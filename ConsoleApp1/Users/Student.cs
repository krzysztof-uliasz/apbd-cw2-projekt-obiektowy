using ConsoleApp1.Enums;

namespace ConsoleApp1.Users;

public class Student(string firstName, string lastName, string indexNumber)
    : Person(firstName, lastName)
{
    public string IndexNumber { get; } = indexNumber;
    public override UserType Type => UserType.Student;
}