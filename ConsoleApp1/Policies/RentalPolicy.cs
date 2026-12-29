using ConsoleApp1.Enums;
using ConsoleApp1.Rentals;
using ConsoleApp1.Users;

namespace ConsoleApp1.Policies;

public class RentalPolicy : IRentalPolicy
{
    private static readonly IReadOnlyDictionary<UserType, int> MaxActiveRentals =
        new Dictionary<UserType, int>
        {
            [UserType.Student]  = 2,
            [UserType.Employee] = 5,
        };

    public const decimal PenaltyPerDayLate = 5.00m; // PLN

    public int GetMaxActiveRentals(Person person) =>
        MaxActiveRentals.TryGetValue(person.Type, out var limit)
            ? limit
            : throw new InvalidOperationException($"No rental limit defined for user type {person.Type}.");

    public decimal CalculatePenalty(Rental rental, DateTime returnedAt) =>
        rental.DaysLate(returnedAt) * PenaltyPerDayLate;
}