using ConsoleApp1.Enums;
using ConsoleApp1.Equipment;

namespace ConsoleApp1.EquipmentServices;
public interface IEquipmentService
{
    void AddEquipment(EquipmentItem equipment);
    EquipmentItem GetEquipmentById(int equipmentId);
    IReadOnlyList<EquipmentItem> GetAll();
    IReadOnlyList<EquipmentItem> GetAvailable();
    void MarkAvailable(int equipmentId);
    void MarkUnavailable(int equipmentId);
    IReadOnlyList<EquipmentItem> GetByStatus(EquipmentStatus status);
    
}