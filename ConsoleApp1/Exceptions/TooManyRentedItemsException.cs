namespace ConsoleApp1.Exceptions;

public class TooManyRentedItemsException(int personId, int limit)
    : RentalSystemException($"User {personId} has reached the limit of {limit} active rentals.");