using ConsoleApp1.Equipment;
using ConsoleApp1.Rentals;
using ConsoleApp1.Users;

namespace ConsoleApp1.RentalServices;

public interface IRentalService
{
    Rental RentEquipment(Person person, EquipmentItem equipment, DateTime rentedAt, int days);
    Rental ReturnEquipment(int rentalId, DateTime returnedAt);
    IReadOnlyList<Rental> GetActiveRentals(Person person);
    IReadOnlyList<Rental> GetOverdueRentals(DateTime now);
    IReadOnlyList<Rental> GetAll();
}