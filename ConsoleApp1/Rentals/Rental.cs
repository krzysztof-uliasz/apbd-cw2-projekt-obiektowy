using ConsoleApp1.Equipment;
using ConsoleApp1.Exceptions;
using ConsoleApp1.Users;

namespace ConsoleApp1.Rentals;

public class Rental
{
    private static int _nextId = 1;

    public int Id { get; } = _nextId++;
    public Person Person { get; }                 // who
    public EquipmentItem Equipment { get; }       // what
    public DateTime RentedAt { get; }             // when
    public DateTime DueDate { get; }              // until when
    public DateTime? ReturnedAt { get; private set; }  // null = not returned yet
    public decimal Penalty { get; private set; }

    public Rental(Person person, EquipmentItem equipment, DateTime rentedAt, int days)
    {
        if (days <= 0)
            throw new ArgumentOutOfRangeException(nameof(days), "Rental period must be at least 1 day.");

        Person = person;
        Equipment = equipment;
        RentedAt = rentedAt;
        DueDate = rentedAt.AddDays(days);
    }

    public int RentalDays => (DueDate - RentedAt).Days;          // for how long
    public bool IsReturned => ReturnedAt.HasValue;
    public bool IsActive => !IsReturned;

    public bool IsOverdue(DateTime now) => IsActive && now > DueDate;

    // null = not returned yet, so we can't say
    public bool? ReturnedOnTime => ReturnedAt is null ? null : ReturnedAt <= DueDate;

    public int DaysLate(DateTime returnDate) =>
        Math.Max(0, (int)Math.Ceiling((returnDate - DueDate).TotalDays));

    public void MarkReturned(DateTime returnedAt, decimal penalty)
    {
        if (IsReturned)
            throw new InvalidStateException($"Rental {Id} has already been returned.");
        if (returnedAt < RentedAt)
            throw new ArgumentException("Return date cannot be before the rental date.", nameof(returnedAt));
        if (penalty < 0)
            throw new ArgumentOutOfRangeException(nameof(penalty), "Penalty cannot be negative.");

        ReturnedAt = returnedAt;
        Penalty = penalty;
    }
}