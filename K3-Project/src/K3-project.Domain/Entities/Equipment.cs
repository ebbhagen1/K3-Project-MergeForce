using System;

public class Equipment
{
    public int EquipmentId { get; }
    public string EquipmentName { get; }
    public string Description { get; }
    public bool Status { get; }
    public int FKCategoryId { get; }
    public int FKLocationId { get; }

    public Equipment(int id, string name, string description, bool status, int fkCategoryId, int fkLocationId)
    {
        EquipmentName = name;
        EquipmentId = id;
        Description = description;
        Status = status;
        FKCategoryId = fkCategoryId;
        FKLocationId = fkLocationId;
    }
    public string GetDescription()
    {
        return $"ID: {EquipmentId} - Name: {EquipmentName}";
    }
  
}