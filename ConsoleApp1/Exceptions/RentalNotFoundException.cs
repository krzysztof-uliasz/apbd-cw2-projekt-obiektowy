namespace ConsoleApp1.Exceptions;

public class RentalNotFoundException(int rentalId)
    : RentalSystemException($"Rental with id {rentalId} not found.");
