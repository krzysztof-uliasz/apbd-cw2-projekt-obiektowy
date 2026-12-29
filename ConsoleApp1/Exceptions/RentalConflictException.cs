namespace ConsoleApp1.Exceptions;

public class RentalConflictException(int equipmentId, DateTime from, int days) 
    : Exception($"Equipment {equipmentId} is already rented for the period from {from} for {days} days.");