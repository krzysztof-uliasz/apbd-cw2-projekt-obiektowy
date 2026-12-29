namespace ConsoleApp1.Equipment;

public class Projector(string name, string manufacturer, int powerDrawInWatts, int lumens)
    : EquipmentItem(name, manufacturer)
{
    public int PowerDrawInWatts { get; } = powerDrawInWatts;
    public int Lumens { get; } = lumens;
}