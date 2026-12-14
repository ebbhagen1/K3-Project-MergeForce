using System;

namespace K3_Project;

class Program
{
    static void Main(string[] args)
    {
        List<Equipment> equipmentList = new List<Equipment>
        {
            new Equipment(1, "Kamera", 1500.00m),
            new Equipment(2, "Mikrofon", 300.00m),
            new Equipment(1, "Spadel", 20.00m)
        };

        //foreach (Equipment equipment in equipmentList)
        //{
        //    Console.WriteLine(equipment.GetDescription());
        //}

        Dictionary<int, Equipment> equipmentsById = new Dictionary<int, Equipment>();

        EquipmentDictionary(equipmentList, equipmentsById);

        FindEquipment(99, equipmentsById);



        static void EquipmentDictionary(List<Equipment> equipmentList, Dictionary<int, Equipment> equipmentsById)
        {
            foreach (Equipment equipment in equipmentList)
            {
                bool added = equipmentsById.TryAdd(equipment.EquipmentId, equipment);


                if (!added)
                {
                    Console.WriteLine($"Dubblet padd-id: {equipment.EquipmentId}");
                }
                else if (added)
                {
                    Console.WriteLine($"Item was added {equipment.EquipmentId}");

                }
            }
        }
        static void FindEquipment(int key, Dictionary<int, Equipment> equipmentsById)
        {
            if (equipmentsById.TryGetValue(key, out Equipment? found))
            {
                Console.WriteLine($"Found: {found.GetDescription()}");
            }
            else
            {
                Console.WriteLine("Item was not found");
            }
        }

        
        
    }
}
