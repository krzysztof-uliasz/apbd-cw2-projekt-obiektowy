using ConsoleApp1.Equipment;

namespace ConsoleApp1.EquipmentServices;

public interface IEquipmentService
{
    public void AddEquipment(EquipmentItem equipment);
    public EquipmentItem GetEquipmentById(int equipmentId);
    public List<EquipmentItem> GetAll();
    public List<EquipmentItem> GetAvailable();
    public void SetAvailable(int equipmentId);
    public void SetUnavailable(int equipmentId);
}