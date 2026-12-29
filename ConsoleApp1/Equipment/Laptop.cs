namespace ConsoleApp1.Equipment;

public class Laptop(string name, string manufacturer, int screenSize, int ramGb)
    : EquipmentItem(name, manufacturer)
{
    public int ScreenSize { get; } = screenSize;
    public int RamGb { get; } = ramGb;
}