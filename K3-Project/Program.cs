using System;

namespace K3_Project;

class Program
{
    static void Main(string[] args)
    {
        List<Equipment> equipmentList = new List<Equipment>
        {
            new Equipment(1, "Kamera", 1500.00m),
            new Equipment(2, "Mikrofon", 300.00m)

        };

        foreach (Equipment equipment in equipmentList)
        {
            Console.WriteLine($"ID: {equipment.EquipmentId}, Name: {equipment.EquipmentName}, Price: {equipment.EquipmentPrice}");
        }
    }
}
