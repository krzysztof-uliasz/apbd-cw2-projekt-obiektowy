using ConsoleApp1.Equipment;
using ConsoleApp1.Exceptions;
using ConsoleApp1.Policies;
using ConsoleApp1.Rentals;
using ConsoleApp1.Users;

namespace ConsoleApp1.RentalServices;

public class RentalService(IRentalPolicy policy) : IRentalService
{
    private readonly List<Rental> _rentals = [];

    public Rental RentEquipment(Person person, EquipmentItem equipment, DateTime rentedAt, int days)
    {
        if (!equipment.IsAvailable)
            throw new EquipmentNotAvailableException(equipment.Id);

        int limit = policy.GetMaxActiveRentals(person);
        if (GetActiveRentals(person).Count >= limit)
            throw new TooManyRentedItemsException(person.Id, limit);

        var rental = new Rental(person, equipment, rentedAt, days);
        equipment.MarkRented();
        _rentals.Add(rental);
        return rental;
    }

    public Rental ReturnEquipment(int rentalId, DateTime returnedAt)
    {
        var rental = _rentals.FirstOrDefault(r => r.Id == rentalId)
                     ?? throw new RentalNotFoundException(rentalId);

        decimal penalty = policy.CalculatePenalty(rental, returnedAt);
        rental.MarkReturned(returnedAt, penalty);
        rental.Equipment.MarkReturned();
        return rental;
    }

    public IReadOnlyList<Rental> GetActiveRentals(Person person) =>
        _rentals.Where(r => r.Person == person && r.IsActive).ToList();

    public IReadOnlyList<Rental> GetOverdueRentals(DateTime now) =>
        _rentals.Where(r => r.IsOverdue(now)).ToList();

    public IReadOnlyList<Rental> GetAll() => _rentals.AsReadOnly();
}