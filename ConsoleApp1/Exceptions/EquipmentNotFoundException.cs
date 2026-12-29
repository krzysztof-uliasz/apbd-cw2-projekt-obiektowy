namespace ConsoleApp1.Exceptions;

public class EquipmentNotFoundException(int equipmentId)
    : RentalSystemException($"Equipment with id {equipmentId} not found.");
