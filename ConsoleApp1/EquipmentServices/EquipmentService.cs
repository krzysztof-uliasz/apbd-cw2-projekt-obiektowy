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
    public IReadOnlyList<EquipmentItem> GetAll() => _equipment.AsReadOnly();
    
    public void MarkAvailable(int equipmentId) => GetEquipmentById(equipmentId).MarkAvailable();

    public void MarkUnavailable(int equipmentId) => GetEquipmentById(equipmentId).MarkUnavailable();
    public IReadOnlyList<EquipmentItem> GetByStatus(EquipmentStatus status) =>
        _equipment.Where(e => e.Status == status).ToList();

    public IReadOnlyList<EquipmentItem> GetAvailable() => GetByStatus(EquipmentStatus.Available);
}