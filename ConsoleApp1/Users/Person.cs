using ConsoleApp1.Enums;

namespace ConsoleApp1.Users;

public abstract class Person(string firstName, string lastName)
{
    private static int _nextId = 1;

    public int Id { get; } = _nextId++;
    public string FirstName { get; } = firstName;
    public string LastName { get; } = lastName;
    public abstract UserType Type { get; }
}