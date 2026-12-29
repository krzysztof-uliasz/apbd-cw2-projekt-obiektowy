namespace ConsoleApp1.Equipment;

public class TV(string name, string manufacturer, int screenSize, bool isOLED) : EquipmentItem(name, manufacturer)
{
    public int ScreenSize { get; } = screenSize;
    public bool IsOLED { get; } = isOLED;
}