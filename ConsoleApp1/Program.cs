using ConsoleApp1.Enums;
using ConsoleApp1.Equipment;
using ConsoleApp1.EquipmentServices;
using ConsoleApp1.Exceptions;
using ConsoleApp1.Policies;
using ConsoleApp1.RentalServices;
using ConsoleApp1.Users;

IEquipmentService equipmentService = new EquipmentService();
IRentalService rentalService = new RentalService(new RentalPolicy());

var day0 = new DateTime(2026, 3, 2);

// Dodanie nowego użytkownika do systemu.
Console.WriteLine("=== Users ===");
var jan  = new Student("Jan", "Kowalski", "s12345");
var ola  = new Student("Ola", "Wisniewska", "s23456");
var anna = new Employee("Anna", "Nowak", "Databases");
Console.WriteLine($"#{jan.Id} {jan.FirstName} {jan.LastName} ({jan.Type})");
Console.WriteLine($"#{ola.Id} {ola.FirstName} {ola.LastName} ({ola.Type})");
Console.WriteLine($"#{anna.Id} {anna.FirstName} {anna.LastName} ({anna.Type})");

// Dodanie nowego sprzętu danego typu.
var laptop1    = new Laptop("Laptop A", "Dell", 14, 16);
var laptop2    = new Laptop("Laptop B", "Lenovo", 16, 32);
var projector  = new Projector("Projector", "Epson", 300, 3500);
var tv         = new TV("TV", "Samsung", 55, true);
var smartboard = new Smartboard("Smartboard", "LG", true, false);
equipmentService.AddEquipment(laptop1);
equipmentService.AddEquipment(laptop2);
equipmentService.AddEquipment(projector);
equipmentService.AddEquipment(tv);
equipmentService.AddEquipment(smartboard);

// Wyświetlenie listy całego sprzętu z aktualnym statusem.
Console.WriteLine();
Console.WriteLine("=== All equipment ===");
foreach (var item in equipmentService.GetAll())
    Console.WriteLine($"#{item.Id} {item.GetType().Name} {item.Name} ({item.Manufacturer}) - {item.Status}");

// Oznaczenie sprzętu jako niedostępnego, np. z powodu uszkodzenia lub serwisu.
Console.WriteLine();
Console.WriteLine("=== Projector is damaged ===");
equipmentService.MarkUnavailable(projector.Id);
Console.WriteLine($"{projector.Name} is now {projector.Status}");

// Wyświetlenie wyłącznie sprzętu dostępnego do wypożyczenia.
Console.WriteLine();
Console.WriteLine("=== Available equipment ===");
foreach (var item in equipmentService.GetAvailable())
    Console.WriteLine($"#{item.Id} {item.GetType().Name} {item.Name} ({item.Manufacturer}) - {item.Status}");

// Wypożyczenie sprzętu użytkownikowi.
Console.WriteLine();
Console.WriteLine("=== Rentals ===");
var janLaptop = rentalService.RentEquipment(jan, laptop1, day0, days: 7);
var janTv     = rentalService.RentEquipment(jan, tv, day0, days: 3);
rentalService.RentEquipment(anna, laptop2, day0, days: 14);
foreach (var rental in rentalService.GetAll())
    Console.WriteLine($"#{rental.Id} {rental.Equipment.Name} -> {rental.Person.FirstName} {rental.Person.LastName}, " +
                      $"{rental.RentedAt:yyyy-MM-dd} to {rental.DueDate:yyyy-MM-dd} ({rental.RentalDays} days)");

// Jeżeli sprzęt ma status niedostępny, nie można go wypożyczyć.
Console.WriteLine();
Console.WriteLine("=== Invalid operations ===");
try
{
    rentalService.RentEquipment(ola, projector, day0, days: 7);
    Console.WriteLine("Ola rented the damaged projector");
}
catch (RentalSystemException e)
{
    Console.WriteLine($"Ola rents the damaged projector: REFUSED - {e.Message}");
}

try
{
    rentalService.RentEquipment(ola, laptop1, day0, days: 7);
    Console.WriteLine("Ola rented Laptop A");
}
catch (RentalSystemException e)
{
    Console.WriteLine($"Ola rents Laptop A (already rented by Jan): REFUSED - {e.Message}");
}

// System powinien blokować wypożyczenie, jeżeli użytkownik przekroczył swój limit.
try
{
    rentalService.RentEquipment(jan, smartboard, day0, days: 7);
    Console.WriteLine("Jan rented a 3rd item");
}
catch (RentalSystemException e)
{
    Console.WriteLine($"Jan rents a 3rd item (student limit is 2): REFUSED - {e.Message}");
}

// Wyświetlenie aktywnych wypożyczeń danego użytkownika.
Console.WriteLine();
Console.WriteLine("=== Jan's active rentals ===");
foreach (var rental in rentalService.GetActiveRentals(jan))
    Console.WriteLine($"#{rental.Id} {rental.Equipment.Name}, due {rental.DueDate:yyyy-MM-dd}");

// Zwrot sprzętu wraz z przeliczeniem ewentualnej kary za opóźnienie.
Console.WriteLine();
Console.WriteLine("=== Return on time ===");
var returnedLaptop = rentalService.ReturnEquipment(janLaptop.Id, day0.AddDays(5));
Console.WriteLine($"{returnedLaptop.Equipment.Name} returned on {returnedLaptop.ReturnedAt:yyyy-MM-dd} " +
                  $"(due {returnedLaptop.DueDate:yyyy-MM-dd}), on time: {returnedLaptop.ReturnedOnTime}, " +
                  $"penalty: {returnedLaptop.Penalty:0.00} PLN");

// Wyświetlenie listy przeterminowanych wypożyczeń.
var day10 = day0.AddDays(10);
Console.WriteLine();
Console.WriteLine($"=== Overdue rentals on {day10:yyyy-MM-dd} ===");
foreach (var rental in rentalService.GetOverdueRentals(day10))
    Console.WriteLine($"#{rental.Id} {rental.Equipment.Name} -> {rental.Person.FirstName} {rental.Person.LastName}, " +
                      $"due {rental.DueDate:yyyy-MM-dd}");

// Zwrot sprzętu wraz z przeliczeniem ewentualnej kary za opóźnienie.
Console.WriteLine();
Console.WriteLine("=== Late return ===");
var returnedTv = rentalService.ReturnEquipment(janTv.Id, day10);
Console.WriteLine($"{returnedTv.Equipment.Name} returned on {returnedTv.ReturnedAt:yyyy-MM-dd} " +
                  $"(due {returnedTv.DueDate:yyyy-MM-dd}), on time: {returnedTv.ReturnedOnTime}, " +
                  $"penalty: {returnedTv.Penalty:0.00} PLN");

try
{
    rentalService.ReturnEquipment(janTv.Id, day10);
    Console.WriteLine("The TV was returned a second time");
}
catch (RentalSystemException e)
{
    Console.WriteLine($"Return the TV a second time: REFUSED - {e.Message}");
}

// Wypożyczenie sprzętu użytkownikowi.
var janSmartboard = rentalService.RentEquipment(jan, smartboard, day10, days: 7);
Console.WriteLine($"Jan's items are back, so he can rent again: {janSmartboard.Equipment.Name}, " +
                  $"due {janSmartboard.DueDate:yyyy-MM-dd}");

// Wygenerowanie krótkiego raportu podsumowującego stan wypożyczalni.
var reportDate = day0.AddDays(16);
var allEquipment = equipmentService.GetAll();
var allRentals = rentalService.GetAll();
Console.WriteLine();
Console.WriteLine($"=== Final report ({reportDate:yyyy-MM-dd}) ===");
Console.WriteLine($"Equipment: {allEquipment.Count} total, " +
                  $"{allEquipment.Count(e => e.Status == EquipmentStatus.Available)} available, " +
                  $"{allEquipment.Count(e => e.Status == EquipmentStatus.Rented)} rented, " +
                  $"{allEquipment.Count(e => e.Status == EquipmentStatus.Unavailable)} unavailable");
Console.WriteLine($"Rentals: {allRentals.Count(r => r.IsActive)} active, " +
                  $"{rentalService.GetOverdueRentals(reportDate).Count} overdue, " +
                  $"{allRentals.Count(r => r.IsReturned)} returned");
Console.WriteLine($"Penalties: {allRentals.Sum(r => r.Penalty):0.00} PLN");
foreach (var rental in rentalService.GetOverdueRentals(reportDate))
    Console.WriteLine($"Overdue: #{rental.Id} {rental.Equipment.Name} -> {rental.Person.FirstName} {rental.Person.LastName}, " +
                      $"due {rental.DueDate:yyyy-MM-dd}");

// Prosty mechanizm filtrowania raportów, np. tylko sprzęt dostępny albo tylko przeterminowane wypożyczenia.
Console.WriteLine();
Console.WriteLine("=== Report filter: rented equipment only ===");
foreach (var item in equipmentService.GetByStatus(EquipmentStatus.Rented))
    Console.WriteLine($"#{item.Id} {item.GetType().Name} {item.Name} ({item.Manufacturer}) - {item.Status}");

Console.WriteLine();
Console.WriteLine("=== Report filter: unavailable equipment only ===");
foreach (var item in equipmentService.GetByStatus(EquipmentStatus.Unavailable))
    Console.WriteLine($"#{item.Id} {item.GetType().Name} {item.Name} ({item.Manufacturer}) - {item.Status}");
