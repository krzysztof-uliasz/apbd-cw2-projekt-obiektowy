using ConsoleApp1.Rentals;
using ConsoleApp1.Users;

namespace ConsoleApp1.Policies;

public interface IRentalPolicy
{
    int GetMaxActiveRentals(Person person);
    decimal CalculatePenalty(Rental rental, DateTime returnedAt);
}