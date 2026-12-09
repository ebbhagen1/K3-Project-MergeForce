using System;

public class Equipment
{
    public int EquipmentId { get; }
    public string EquipmentName { get; }
    public decimal EquipmentPrice { get; }

    public Equipment(int id, string name, decimal price)
    {
        EquipmentName = name;
        EquipmentPrice = price;
        EquipmentId = id;
    }
    public string GetDescription()
    {
        return $"ID: {EquipmentId} - Price: {EquipmentPrice} - Name: {EquipmentName}";
    }
  
}