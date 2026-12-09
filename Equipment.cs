public class Equipment
{
    public int EquipmentId { get; }
    public string Name { get; }
    public string Status { get; }

    public Equipment(int equipmentId, string name, string status)
    {
        EquipmentId = equipmentId;
        Name = name;
        Status = status;
    }
}