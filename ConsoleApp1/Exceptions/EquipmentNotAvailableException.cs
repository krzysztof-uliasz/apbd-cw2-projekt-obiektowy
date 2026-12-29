namespace ConsoleApp1.Exceptions;

public class EquipmentNotAvailableException(int equipmentId)
    : RentalSystemException($"Equipment with id {equipmentId} is not available.");
