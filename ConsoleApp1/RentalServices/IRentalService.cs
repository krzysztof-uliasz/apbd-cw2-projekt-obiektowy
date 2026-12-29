using ConsoleApp1.Equipment;
using ConsoleApp1.Users;

namespace ConsoleApp1.RentalServices;

public interface IRentalService
{
    public void CreateRental(Person person, EquipmentItem equipment, DateTime from, DateTime to, DateTime actualReturn);
    public void CancelRental(int rentalId);
    public List<Rental> GetUserRentals(Person person);
    public List<Rental> GetAll();
}