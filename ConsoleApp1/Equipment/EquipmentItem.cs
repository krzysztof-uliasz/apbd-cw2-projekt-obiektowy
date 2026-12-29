using ConsoleApp1.Enums;
using ConsoleApp1.Exceptions;

namespace ConsoleApp1.Equipment;

public abstract class EquipmentItem(string name, string manufacturer)
{
    private static int _nextId = 1;

    public int Id { get; } = _nextId++;
    public string Name { get; } = name;
    public string Manufacturer { get; } = manufacturer;
    public EquipmentStatus Status { get; private set; } = EquipmentStatus.Available;

    public bool IsAvailable => Status == EquipmentStatus.Available;

    public void MarkRented()
    {
        if (!IsAvailable)
            throw new EquipmentNotAvailableException(Id);
        Status = EquipmentStatus.Rented;
    }

    public void MarkReturned()
    {
        if (Status != EquipmentStatus.Rented)
            throw new InvalidStateException($"Equipment {Id} is not rented, so it cannot be returned.");
        Status = EquipmentStatus.Available;
    }

    public void MarkUnavailable()
    {
        if (Status == EquipmentStatus.Rented)
            throw new InvalidStateException($"Equipment {Id} is currently rented. Return it first.");
        Status = EquipmentStatus.Unavailable;
    }

    public void MarkAvailable()
    {
        if (Status == EquipmentStatus.Rented)
            throw new InvalidStateException($"Equipment {Id} is currently rented and can only become available by being returned.");
        Status = EquipmentStatus.Available;
    }
}