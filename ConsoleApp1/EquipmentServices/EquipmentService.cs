using ConsoleApp1.Enums;
using ConsoleApp1.Equipment;
using ConsoleApp1.Exceptions;

namespace ConsoleApp1.EquipmentServices;

public class EquipmentService : IEquipmentService
{
    private readonly List<EquipmentItem> _equipment = [];

    public void AddEquipment(EquipmentItem equipment)
    {
        _equipment.Add(equipment);
    }

    public EquipmentItem GetEquipmentById(int equipmentId)
    {
        return _equipment.FirstOrDefault(equipment => equipment.Id == equipmentId) 
               ?? throw new EquipmentNotFoundException(equipmentId);
    }

    public List<EquipmentItem> GetAll()
    {
        return _equipment;
    }

    public List<EquipmentItem> GetAvailable()
    {
        return _equipment.Where(equipment => equipment.Status == EquipmentStatus.Available).ToList();
    }

    public void SetAvailable(int equipmentId)
    {
        GetEquipmentById(equipmentId).Status = EquipmentStatus.Available;
    }

    public void SetUnavailable(int equipmentId)
    {
        GetEquipmentById(equipmentId).Status = EquipmentStatus.Unavailable;
    }
}