using System;

namespace K3_Project;

class Program
{
    static void Main(string[] args)
    {
        List<Equipment> equipmentList = new List<Equipment>
        {
            new Equipment(1, "Kamera", "Canon EOS", false, 1, 1),
            new Equipment(2, "Spadel", "Röd", false, 2, 1),
            new Equipment(3, "Mikrofon", "HyperX", false, 1, 2),
            new Equipment(4, "Tält", "3 man storlek", false, 3, 2),
            new Equipment(3, "Mikrofon", "HyperX", false, 1, 2)

        };

        List<Category> categoryList = new List<Category>
        {
            new Category(1, "Film"),
            new Category(2, "Trädgård"),
            new Category(3, "Friluftsliv")
        };

        List<Location> locationList = new List<Location>
        {
            new Location(1, "Förråd", "Har tre hyllor"),
            new Location(2, "Klubbstugan", "Har fem hyllor")
        };
        List<LoanRequest> loanRequestList = new List<LoanRequest>
        {
            new LoanRequest(1, "Fred Dull", "fred.dull@email.se", new DateTime(2027, 1, 2), new DateTime(2027, 1, 15), new DateTime(2027, 1, 29), 2)
        };

        //foreach (Equipment equipment in equipmentList)
        //{
        //    Console.WriteLine(equipment.GetDescription());
        //}

        Dictionary<int, Equipment> equipmentsById = new Dictionary<int, Equipment>();

        EquipmentDictionary(equipmentList, equipmentsById);

        FindEquipment(3, equipmentsById);


        var equipmentById = equipmentList
            .Where(equipment => equipment.Status == false && equipment.FKCategoryId == 1)
            .OrderBy(equipment => equipment.EquipmentId)
            .Select(equipment => $"{equipment.EquipmentId} | {equipment.EquipmentName} | {FindCategoryName(equipment.FKCategoryId, categoryList)} | {equipment.Description}");


        if (equipmentById.Count() == 0)
        {
            Console.WriteLine("No matches for filtered");
        }
        else
        {
            Console.WriteLine("Filter by status and category:");
            foreach (string line in equipmentById)
            {
                Console.WriteLine(line);
            }
        }


        

        var equipmentByCategory = equipmentList.GroupBy(equipment => equipment.FKCategoryId);
        foreach(var group in equipmentByCategory)
        {
            Console.WriteLine($"{FindCategoryName(group.Key, categoryList)}: {group.Count()}");
        }

        static void EquipmentDictionary(List<Equipment> equipmentList, Dictionary<int, Equipment> equipmentsById)
        {
            foreach (Equipment equipment in equipmentList)
            {
                bool added = equipmentsById.TryAdd(equipment.EquipmentId, equipment);


                if (!added)
                {
                    Console.WriteLine($"Double padd-id: {equipment.EquipmentId}");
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
        
        static string FindCategoryName(int key, List<Category> categoryList)
        {
            foreach(Category category in categoryList)
            {
                if(category.CategoryId == key)
                {
                    return category.CategoryName;
                }
            }
            return "Unknown";
        }
    }
}
