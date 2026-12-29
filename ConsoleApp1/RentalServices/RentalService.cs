using ConsoleApp1.Enums;
using ConsoleApp1.Equipment;
using ConsoleApp1.Exceptions;
using ConsoleApp1.Policies;
using ConsoleApp1.Rentals;
using ConsoleApp1.Users;

namespace ConsoleApp1.RentalServices;

public class RentalService(IRentalPolicy policy) : IRentalService{
    private readonly List<Rental> _rentals = [];
    
    public void CreateRental(Person person, EquipmentItem equipment, DateTime rentedAt, int days)
    {
        if (equipment.Status != EquipmentStatus.Available)
        {
            throw new EquipmentNotAvailableException(equipment.Id);
        }

        int activeUserRentals = _rentals.Count(rental => 
            rental.Person == person);

        if (activeUserRentals >= policy.GetMaxActiveRentals(person))
        {
            throw new TooManyRentedItemsException(person.Id);
        }

        bool rentalsConflict = _rentals.Any(rentals =>
            rentals.Equipment == equipment);

        if (rentalsConflict)
        {
            throw new RentalConflictException(equipment.Id, rentedAt, days);
        }
        
        var newRental = new Rental(person, equipment, rentedAt, days);
        _rentals.Add(newRental);
    }

    public List<Rental> GetUserRentals(Person person)
    {
        return _rentals.Where(rentals => rentals.Person == person && rentals.IsActive).ToList();
    }

    public List<Rental> GetAll()
    {
        return _rentals;
    }
}